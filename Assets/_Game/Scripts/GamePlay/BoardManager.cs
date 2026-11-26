using Base;
using Base.Sound;
using DG.Tweening;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace GamePlay
{
    public class BoardManager : Singleton<BoardManager>
    {
        [Header("Prefab")]
        [SerializeField] private Card _cardPrefab;

        [Header("Display")]
        [SerializeField] private Transform _center;

        private LevelData _levelData;
        private bool[] _removed;
        private Card[] _cards;

        private GamePlayConfigSO _config;

        [Header("Tutorial / Fixed Level")]
        [SerializeField] private FixedLevelSO _fixedLevel;

        [SerializeField] private PendingCardController _pendingController;
        [SerializeField] private HintController _hintController;
        private Geometry.GeometryIndex _geometry;
        List<Card> _blockedCache = new();
        private readonly List<int> _blockerIds = new();

        [Header("Slide Effect")]
        [SerializeField] private float _slideDuration = 0.45f;
        [SerializeField] private float _slideOutDuration = 0.25f;
        [SerializeField] private float _slideLayerDelay = 0.06f;

        private bool _isAnimating;
        private int _score;
        private int[] _effectIndex;
        private bool _levelEnded;
        [SerializeField] private bool _forceTutorial;
        private Tween _effectTween;
        [SerializeField] CardCompleteEffect[] _effectList;
        [SerializeField] float _effectSpawnRate = 0.01f;
        private void Start()
        {
            _config = GlobalObject.instance.dataManager.gamePlayConfigSO;
        }

        private void OnEnable()
        {
            GamePlayEvent.GameLose += OnGameLose;
            GamePlayEvent.GameWin += OnGameWin;
            GamePlayEvent.HighlightActiveCard += OnHighlightActiveCard;
            GamePlayEvent.ActiveGamePlay += OnActiveGamePlay;
            GamePlayEvent.HintFound += OnHintFound;
        }

        private void OnDisable()
        {
            GamePlayEvent.GameLose -= OnGameLose;
            GamePlayEvent.GameWin -= OnGameWin;
            GamePlayEvent.HighlightActiveCard -= OnHighlightActiveCard;
            GamePlayEvent.ActiveGamePlay -= OnActiveGamePlay;
            GamePlayEvent.HintFound -= OnHintFound;
        }

        #region Events

        private void OnGameLose()
        {
            _levelEnded = true;
            ClearProgress();
            UIManager.instance.Show<PanelLose>();
        }

        private void OnGameWin()
        {
            UIManager.instance.Show<PanelWin>();
        }

        private void OnHintFound(int id1, int id2)
        {
            if (_cards == null ||
                id1 < 0 || id1 >= _cards.Length ||
                id2 < 0 || id2 >= _cards.Length)
            {
                return;
            }

            ClearHint();

            if (_cards[id1] != null)
                _cards[id1].ViewHint(true);

            if (_cards[id2] != null)
                _cards[id2].ViewHint(true);
        }
        void OnHighlightActiveCard(bool enable)
        {
            ShowBlockedCards(enable);
        }
        void OnActiveGamePlay()
        {
            if (!TryRestoreLevel())
                GenerateLevel();
        }
        #endregion
        bool IsLevelTutorial()
        {
            return GlobalObject.instance.dataManager.gameData.level == 1;
        }
        [Button]
        public void GenerateLevel()
        {
            KillEffect();
            _blockedCache.Clear();
            _levelEnded = false;
            _score = 0;
            if (_config == null)
                _config = GlobalObject.instance.dataManager.gamePlayConfigSO;

            if (_config == null)
            {
                Debug.LogError("GamePlayConfigSO is missing.");
                return;
            }

            if (_center == null)
            {
                Debug.LogError("Board center Transform is missing.");
                return;
            }

            int fixedPendingStartId = -1;

            if (IsLevelTutorial())
            {
                _levelData = _fixedLevel.BuildLevelData(out fixedPendingStartId);
            }
            else
            {
                LevelGenerator generator = new LevelGenerator();
                _levelData = generator.Generate(_config, _center.position, _pendingController.maxCapacity);
            }

            if (_levelData == null ||
                _levelData.tiles == null ||
                _levelData.tiles.Count == 0)
            {
                Debug.LogError("Level generation failed or returned no tiles.");
                return;
            }

            if (IsLevelTutorial() == false)
            {
                // Validation is diagnostic only. A failed validation does
                // not prevent the generated board from being spawned.
                bool isValid = Validator.Validate(_levelData, _pendingController.maxCapacity);

                if (!isValid)
                {
                    Debug.LogWarning(
                        "Level validation failed. Spawning board anyway."
                    );
                }
            }

            if (_levelData.tiles.Exists(tile => tile == null || tile.faceId < 0))
            {
                Debug.LogError(
                    "Level contains a null tile or a tile with an invalid faceId."
                );
                return;
            }
            ResetLevel();

            _removed = new bool[_levelData.tiles.Count];
            _cards = new Card[_levelData.tiles.Count];
            _effectIndex = new int[_levelData.tiles.Count];
            _geometry = Geometry.CreateIndex(_levelData.tiles);

            if (IsLevelTutorial())
            {
                SpawnFixedLevel(fixedPendingStartId);
            }
            else
            {
                SpawnBoard();
            }

            PlaySpawnEffect();
            GamePlayEvent.LevelStart?.Invoke();

            if (IsLevelTutorial())
                ApplyFixedPending(fixedPendingStartId);

            ShowBlockedCards(GlobalObject.instance.dataManager.settingData.highlightActiveCard);
            SaveProgress();
        }

        // Spawns only the board tiles of a fixed level (ids below
        // pendingStartId). Pending tiles have no on-board position and must
        // not be instantiated as board cards.
        private void SpawnFixedLevel(int pendingStartId)
        {
            CardCollectionSO collection =
                GlobalObject.instance.dataManager.cardCollectionSO;

            Vector2 center = _center != null
                ? (Vector2)_center.position
                : Vector2.zero;

            Vector2 offset = CalculateBoardCenterOffset(_levelData);

            foreach (Tile tile in _levelData.tiles)
            {
                if (tile.id >= pendingStartId)
                    continue;

                Vector2 localPosition = GetTileLocalPosition(tile);

                Vector3 position = new Vector3(
                    center.x + localPosition.x - offset.x,
                    center.y + localPosition.y - offset.y,
                    0
                );

                Card card = Instantiate(
                    _cardPrefab,
                    position,
                    Quaternion.identity,
                    _center
                );

                card.Initialize(tile, collection.GetCardInfo(tile.faceId).image, true);
                _effectIndex[tile.id] = -1;
                _cards[tile.id] = card;
            }
        }

        // Spawns the pending-preset cards off-board and drops them straight
        // into the Pending slots (no on-board card, so RemoveTile first).
        private void ApplyFixedPending(int pendingStartId)
        {
            CardCollectionSO collection =
                GlobalObject.instance.dataManager.cardCollectionSO;

            List<Card> pendingCards = new List<Card>();

            for (int id = pendingStartId; id < _levelData.tiles.Count; id++)
            {
                Tile tile = _levelData.tiles[id];

                RemoveTile(id);

                Card card = Instantiate(
                    _cardPrefab,
                    _pendingController.transform.position,
                    Quaternion.identity,
                    _center
                );

                card.Initialize(tile, collection.GetCardInfo(tile.faceId).image, true);
                _effectIndex[id] = -1;
                _cards[id] = card;
                pendingCards.Add(card);
            }

            _pendingController.RestoreCards(pendingCards);
        }

        private void SpawnBoard(LevelProgressData restore = null)
        {
            CardCollectionSO collection =
                GlobalObject.instance.dataManager.cardCollectionSO;

            Vector2 center = _center != null
                ? (Vector2)_center.position
                : Vector2.zero;

            Vector2 offset = CalculateBoardCenterOffset(_levelData);

            foreach (Tile tile in _levelData.tiles)
            {
                // Resuming: pairs that were already matched have no card anymore.
                if (restore != null && restore.tiles[tile.id].state == SavedTile.Matched)
                    continue;

                Vector2 localPosition = GetTileLocalPosition(tile);

                Vector3 position = new Vector3(
                    center.x + localPosition.x - offset.x,
                    center.y + localPosition.y - offset.y,
                    0
                );

                Card card = Instantiate(
                    _cardPrefab,
                    position,
                    Quaternion.identity,
                    _center
                );

                card.Initialize(tile, collection.GetCardInfo(tile.faceId).image, true);
                int effectIndex;

                if (restore != null)
                    effectIndex = _effectIndex[tile.id];
                else if (_effectList.Length > 0 && UnityEngine.Random.Range(0, 1f) <= _effectSpawnRate)
                    effectIndex = UnityEngine.Random.Range(0, _effectList.Length);
                else
                    effectIndex = -1;

                _effectIndex[tile.id] = effectIndex;

                if (effectIndex >= 0 && effectIndex < _effectList.Length)
                    card.AddSpecialEffect(_effectList[effectIndex]);

                _cards[tile.id] = card;
            }
        }

        private Vector2 GetTileLocalPosition(Tile tile)
        {
            return new Vector2(
                tile.x * _config.tileWidth * 0.5f +
                tile.layer * _config.layerOffsetX,

                tile.y * _config.tileHeight * 0.5f +
                tile.layer * _config.layerOffsetY
            );
        }

        public void SelectCard(Card card)
        {
            if (card == null || _removed == null)
                return;

            int index = card.data.id;

            if (index < 0 || index >= _removed.Length || _removed[index])
                return;

            if (!IsCardFree(card))
            {
                SoundManager.instance.PlayAudioOnce(SFXEnum.CardIsBlocked);
                HapticManager.PlayHaptic(Lofelt.NiceVibrations.HapticPatterns.PresetType.MediumImpact);
                AddToBlockedCache(card);
                ShowWarningBlocked(card);
                return;
            }

            SoundManager.instance.PlayAudioOnce(SFXEnum.SelectCard);
            HapticManager.PlayHaptic();
            _pendingController.AddCard(card);
            CheckBlockedCache();
            SaveProgress();
        }
        public bool SelectCardPair(Card card1, Card card2)
        {
            if (_pendingController.EmptySlotCount() < 2)
                return false;

            SelectCard(card1);
            SelectCard(card2);
            return true;
        }
        public bool SelectCardPair(int id1, int id2)
        {
            return SelectCardPair(_cards[id1], _cards[id2]);
        }
        public void ShowWarningBlocked(Card card)
        {
            card.ShowBlocked(GetBlockingCards(card, true));
        }
        public void RemoveTile(int index)
        {
            if (_removed == null || index < 0 || index >= _removed.Length)
                return;

            _removed[index] = true;
        }
        public bool IsCardFree(Card card)
        {
            return Rules.IsFree(card.data.id, _levelData.tiles, _removed, _geometry);
        }
        public void RemovePair(int id1, int id2)
        {
            if (_removed == null ||
                id1 < 0 || id1 >= _removed.Length ||
                id2 < 0 || id2 >= _removed.Length)
            {
                return;
            }

            ClearHint();

            _removed[id1] = true;
            _removed[id2] = true;

            if (_cards[id1] != null)
                _cards[id1].Remove();

            if (_cards[id2] != null)
                _cards[id2].Remove();
            _score += _config.pairPoint;
            SoundManager.instance.PlayAudioOnce(SFXEnum.PairComplete);
            GamePlayEvent.CompleteCardPair?.Invoke(_config.pairPoint);
            CheckWin();
        }

        private void CheckWin()
        {
            if (_removed == null)
                return;

            foreach (bool value in _removed)
            {
                if (!value)
                {
                    SaveProgress();
                    return;
                }
            }
            GameWin();
        }
        [Button]
        void GameWin()
        {
            _levelEnded = true;
            ClearProgress();
            GlobalObject.instance.dataManager.gameData.level++;
            GamePlayEvent.GameWin?.Invoke();
        }
        private void ResetLevel()
        {
            if (_center == null)
                return;

            for (int i = _center.childCount - 1; i >= 0; i--)
                Destroy(_center.GetChild(i).gameObject);
        }

        private Vector2 CalculateBoardCenterOffset(LevelData data)
        {
            if (data == null || data.tiles == null || data.tiles.Count == 0)
                return Vector2.zero;

            float minX = float.MaxValue;
            float maxX = float.MinValue;
            float minY = float.MaxValue;
            float maxY = float.MinValue;

            foreach (Tile tile in data.tiles)
            {
                Vector2 position = GetTileLocalPosition(tile);

                minX = Mathf.Min(minX, position.x);
                maxX = Mathf.Max(maxX, position.x);
                minY = Mathf.Min(minY, position.y);
                maxY = Mathf.Max(maxY, position.y);
            }

            return new Vector2(
                (minX + maxX) * 0.5f,
                (minY + maxY) * 0.5f
            );
        }

        public void ActiveHint()
        {
            if (_levelData == null || _removed == null || _hintController == null)
                return;

            _hintController.ShowHint(_levelData.tiles, _removed);
        }

        private void ClearHint()
        {
            if (_cards == null)
                return;

            foreach (Card card in _cards)
            {
                if (card != null)
                    card.ViewHint(false);
            }
        }
        public bool GetHint(out HintResult hint)
        {
            return _hintController.GetHint(_levelData.tiles, _removed, out hint);
        }
        [Button]
        public void ShuffleBoard()
        {
            if (_levelData == null || _removed == null || _pendingController == null || _isAnimating)
                return;

            bool success = SuffleController.Shuffle(
                _levelData.tiles,
                _removed,
                _pendingController.GetPendingFaces(),
                _pendingController.maxCapacity,
                100000,
               UnityEngine.Random.Range(0, int.MaxValue),
                3,
                0.8f
            );

            if (!success)
            {
                Debug.LogWarning("Cannot find a solvable shuffle.");
                return;
            }

            PlayShuffleEffect();
            GlobalObject.instance.dataManager.gameData.boosterSuffleCount--;
            SaveProgress();
            GamePlayEvent.ActiveBooster?.Invoke();
        }

        private void KillEffect()
        {
            _effectTween?.Kill();
            _effectTween = null;
            _isAnimating = false;
        }

        private void PlaySpawnEffect()
        {
            _isAnimating = true;
            float total = SlideInAll();

            _effectTween = DOVirtual
                .DelayedCall(total, () => _isAnimating = false, false)
                .SetLink(gameObject);
        }

        private void PlayShuffleEffect()
        {
            _isAnimating = true;
            float outTime = SlideOutAll();

            _effectTween = DOVirtual.DelayedCall(outTime, () =>
            {
                // Card đã ra ngoài màn hình nên đổi mặt bài lúc này.
                RefreshBoardFaces();

                float inTime = SlideInAll();
                _effectTween = DOVirtual
                    .DelayedCall(inTime, () => _isAnimating = false, false)
                    .SetLink(gameObject);
            }, false).SetLink(gameObject);
        }

        // Trả về tổng thời gian hiệu ứng.
        private float SlideInAll()
        {
            float total = 0f;

            foreach (Tile tile in _levelData.tiles)
            {
                if (_removed[tile.id])
                    continue;

                Card card = _cards[tile.id];

                if (card == null)
                    continue;

                float delay = tile.layer * _slideLayerDelay;
                card.PlaySlideIn(GetOffscreenX(IsLeftSide(card)), _slideDuration, delay);
                total = Mathf.Max(total, delay + _slideDuration);
            }

            return total;
        }

        private float SlideOutAll()
        {
            int maxLayer = 0;

            foreach (Tile tile in _levelData.tiles)
                maxLayer = Mathf.Max(maxLayer, tile.layer);

            float total = 0f;

            foreach (Tile tile in _levelData.tiles)
            {
                if (_removed[tile.id])
                    continue;

                Card card = _cards[tile.id];

                if (card == null)
                    continue;

                // Layer cao ra trước.
                float delay = (maxLayer - tile.layer) * _slideLayerDelay;
                card.PlaySlideOut(GetOffscreenX(IsLeftSide(card)), _slideOutDuration, delay);
                total = Mathf.Max(total, delay + _slideOutDuration);
            }

            return total;
        }

        private bool IsLeftSide(Card card)
        {
            float dx = card.homePosition.x - _center.position.x;

            // Cột giữa: chia đều hai bên theo id.
            if (Mathf.Abs(dx) < 0.01f)
                return card.data.id % 2 == 0;

            return dx < 0f;
        }

        private float GetOffscreenX(bool leftSide)
        {
            Camera cam = Camera.main;
            float halfWidth = cam != null ? cam.orthographicSize * cam.aspect : 10f;
            float camX = cam != null ? cam.transform.position.x : 0f;
            float margin = _config.tileWidth;

            return leftSide
                ? camX - halfWidth - margin
                : camX + halfWidth + margin;
        }

        private void RefreshBoardFaces()
        {
            CardCollectionSO collection =
                GlobalObject.instance.dataManager.cardCollectionSO;

            foreach (Tile tile in _levelData.tiles)
            {
                if (_removed[tile.id])
                    continue;

                _cards[tile.id].Initialize(tile, collection.GetCardInfo(tile.faceId).image, false);
            }
            foreach (Card card in _blockedCache)
                card.ViewBlocked(false);
            _blockedCache.Clear();
        }

        public void RestorePendingCard(Card card)
        {
            if (card == null || _removed == null || _levelData == null)
                return;

            int id = card.data.id;

            if (id < 0 || id >= _removed.Length)
                return;

            _removed[id] = false;
            card.SetInteractable(true);

            Vector2 center = _center != null
                ? (Vector2)_center.position
                : Vector2.zero;

            Vector2 offset = CalculateBoardCenterOffset(_levelData);
            Vector2 localPosition = GetTileLocalPosition(card.data);

            Vector3 position = new Vector3(
                center.x + localPosition.x - offset.x,
                center.y + localPosition.y - offset.y,
                0
            );

            card.Return2Board(position, 0.3f);
            GlobalObject.instance.dataManager.gameData.boosterUndoCount--;
            GamePlayEvent.ActiveBooster?.Invoke();
            SaveProgress();
        }

        public void Undo()
        {
            if (_pendingController != null)
                _pendingController.Undo();
        }
        public List<Card> GetBlockingCards(Card card, bool bothSides = false)
        {
            return card == null
                ? new List<Card>()
                : GetBlockingCards(card.data.id, bothSides);
        }

        public List<Card> GetBlockingCards(int id, bool bothSides = false)
        {
            var result = new List<Card>();
            GetBlockingCards(id, result, bothSides);
            return result;
        }

        // Bản không cấp phát: truyền list tái sử dụng.
        public void GetBlockingCards(int id, List<Card> result, bool bothSides = false)
        {
            result.Clear();

            if (_levelData == null || _removed == null || _cards == null)
                return;

            Rules.GetBlockers(
                id,
                _levelData.tiles,
                _removed,
                _geometry,
                _blockerIds,
                bothSides
            );

            for (int i = 0; i < _blockerIds.Count; i++)
            {
                Card c = _cards[_blockerIds[i]];

                if (c != null)
                    result.Add(c);
            }
        }

        public void AddToBlockedCache(Card card)
        {
            if (_blockedCache.Contains(card) == false)
            {
                _blockedCache.Add(card);
                card.ViewBlocked(true);
            }
        }
        public void CheckBlockedCache()
        {
            for (int i = _blockedCache.Count - 1; i >= 0; i--)
            {
                if (IsCardFree(_blockedCache[i]))
                {
                    _blockedCache[i].ViewBlocked(false);
                    _blockedCache.RemoveAt(i);
                }
            }
        }
        void ShowBlockedCards(bool isShow)
        {
            foreach (Card card in _cards)
            {
                if (card != null && IsCardFree(card) == false)
                {
                    card.ViewBlocked(isShow);
                }
            }
            foreach (Card card in _blockedCache)
                card.ViewBlocked(true);
        }
        #region Progress (resume an unfinished level)

        // Resumes the level saved by SaveProgress. Returns false when there is no
        // valid save, so the caller generates a new level instead.
        private bool TryRestoreLevel()
        {
            if (_config == null || _center == null || _pendingController == null)
                return false;

            GameData data = GlobalObject.instance.dataManager.gameData;

            if (!data.TryLoadLevelProgress(out LevelProgressData saved))
                return false;

            if (!saved.IsValid(data.level, _pendingController.maxCapacity))
            {
                Debug.LogWarning("Saved level progress is invalid and was discarded.");
                data.ClearLevelProgress();
                return false;
            }

            KillEffect();
            _blockedCache.Clear();
            _levelEnded = false;

            _levelData = new LevelData
            {
                tiles = saved.ToTiles(),
                solution = new List<int>()
            };

            ResetLevel();

            int count = _levelData.tiles.Count;
            _removed = new bool[count];
            _cards = new Card[count];
            _effectIndex = new int[count];
            _geometry = Geometry.CreateIndex(_levelData.tiles);

            for (int i = 0; i < count; i++)
            {
                SavedTile tile = saved.tiles[i];

                _removed[i] = tile.state != SavedTile.OnBoard;
                _effectIndex[i] = tile.effect >= 0 && tile.effect < _effectList.Length
                    ? tile.effect
                    : -1;
            }

            SpawnBoard(saved);
            PlaySpawnEffect();

            // LevelStart resets Pending and the score, so they are restored after it.
            GamePlayEvent.LevelStart?.Invoke();

            List<Card> pendingCards = new List<Card>(saved.pending.Count);

            foreach (int id in saved.pending)
                pendingCards.Add(_cards[id]);

            _pendingController.RestoreCards(pendingCards);

            _score = saved.score;
            GamePlayEvent.RestoreScore?.Invoke(_score);

            ShowBlockedCards(GlobalObject.instance.dataManager.settingData.highlightActiveCard);
            return true;
        }

        private void SaveProgress()
        {
            if (_levelEnded || _levelData == null || _removed == null || _pendingController == null)
                return;

            if (GlobalObject.instance == null)
                return;

            // Pairs still merging already count: they are matched and will score.

            LevelProgressData progress = new LevelProgressData(
                GlobalObject.instance.dataManager.gameData.level,
                _score,
                _levelData.tiles,
                _removed,
                _pendingController.GetPendingCardIds(),
                _effectIndex
            );

            GlobalObject.instance.dataManager.gameData.SaveLevelProgress(progress);
        }

        private void ClearProgress()
        {
            if (GlobalObject.instance == null)
                return;

            GlobalObject.instance.dataManager.gameData.ClearLevelProgress();
        }

        private void OnApplicationPause(bool pause)
        {
            if (pause)
                SaveProgress();
        }

        private void OnApplicationQuit()
        {
            SaveProgress();
        }

        #endregion

        public void AutoComplete(int pairCount)
        {
            Debug.LogError("auto complete " + pairCount);
            _pendingController.AutoComplete(pairCount);
        }
        public List<Card> FindCardByFaceId(int faceId)
        {
            List<Card> list = new();
            for (int i = 0; i < _cards.Length; i++)
            {
                if (_cards[i] != null && _cards[i].data.faceId == faceId && _removed[i] == false)
                    list.Add(_cards[i]);
            }
            return list;
        }
        public List<Card> GetActiveCards()
        {
            List<Card> activeCards = new();
            for (int i = 0; i < _cards.Length; i++)
            {
                if (_removed[i] == false)
                    activeCards.Add(_cards[i]);
            }
            return activeCards;
        }
        public Card GetCard(int cardId)
        {
            return _cards[cardId];
        }
    }
}
