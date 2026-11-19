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

        [SerializeField] private PendingCardController _pendingController;
        [SerializeField] private HintController _hintController;
        private Geometry.GeometryIndex _geometry;
        List<Card> _blockedCache = new();
        private readonly List<int> _blockerIds = new();
        [SerializeField] StimulationManager _stimulationManager;
        private void Start()
        {
            _config = GlobalObject.instance.dataManager.gamePlayConfigSO;
            GenerateLevel();
        }

        private void OnEnable()
        {
            GamePlayEvent.GameLose += OnGameLose;
            GamePlayEvent.GameWin += OnGameWin;
            GamePlayEvent.HighlightActiveCard += OnHighlightActiveCard;

            if (_hintController != null)
                _hintController.HintFound += OnHintFound;
        }

        private void OnDisable()
        {
            GamePlayEvent.GameLose -= OnGameLose;
            GamePlayEvent.GameWin -= OnGameWin;
            GamePlayEvent.HighlightActiveCard -= OnHighlightActiveCard;

            if (_hintController != null)
                _hintController.HintFound -= OnHintFound;
        }

        #region Events

        private void OnGameLose()
        {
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
        #endregion

        [Button]
        public void GenerateLevel()
        {
            _blockedCache.Clear();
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

            LevelGenerator generator = new LevelGenerator();
            _levelData = generator.Generate(_config, _center.position, _pendingController.maxCapacity);

            if (_levelData == null ||
                _levelData.tiles == null ||
                _levelData.tiles.Count == 0)
            {
                Debug.LogError("Level generation failed or returned no tiles.");
                return;
            }

            // Validation is diagnostic only. A failed validation does
            // not prevent the generated board from being spawned.
            bool isValid = Validator.Validate(_levelData, _pendingController.maxCapacity);

            if (!isValid)
            {
                Debug.LogWarning(
                    "Level validation failed. Spawning board anyway."
                );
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
            _geometry = Geometry.CreateIndex(_levelData.tiles);

            SpawnBoard();
            GamePlayEvent.LevelStart?.Invoke();
            ShowBlockedCards(GlobalObject.instance.dataManager.settingData.highlightActiveCard);
        }

        private void SpawnBoard()
        {
            CardCollectionSO collection =
                GlobalObject.instance.dataManager.cardCollectionSO;

            Vector2 center = _center != null
                ? (Vector2)_center.position
                : Vector2.zero;

            Vector2 offset = CalculateBoardCenterOffset(_levelData);

            foreach (Tile tile in _levelData.tiles)
            {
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
                List<Card> blockedList = GetBlockingCards(card, true);
                foreach (Card block in blockedList)
                    block.Shake();
                card.Shake();
                return;
            }

            SoundManager.instance.PlayAudioOnce(SFXEnum.SelectCard);
            HapticManager.PlayHaptic();
            _pendingController.AddCard(card);
            CheckBlockedCache();
        }
        public bool SelectCardPair(Card card1, Card card2)
        {
            if (_pendingController.EmptySlotCount() < 2)
                return false;

            SelectCard(card1);
            SelectCard(card2);
            return true;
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
            SoundManager.instance.PlayAudioOnce(SFXEnum.PairComplete);
            _stimulationManager.Show();
            CheckWin();
        }

        private void CheckWin()
        {
            if (_removed == null)
                return;

            foreach (bool value in _removed)
            {
                if (!value)
                    return;
            }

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

        [Button]
        public void ShuffleBoard()
        {
            if (_levelData == null || _removed == null || _pendingController == null)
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

            RefreshBoardFaces();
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

            card.MoveTo(position, 0.3f);
            card.ResetSortingOrder();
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
    }
}
