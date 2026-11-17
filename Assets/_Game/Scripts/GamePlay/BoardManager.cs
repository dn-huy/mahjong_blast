using Base;
using DG.Tweening;
using Sirenix.OdinInspector;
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
        private void Start()
        {
            _config = GlobalObject.instance.dataManager.gamePlayConfigSO;
            GenerateLevel();
        }

        private void OnEnable()
        {
            GamePlayEvent.GameLose += OnGameLose;
            GamePlayEvent.GameWin += OnGameWin;

            if (_hintController != null)
                _hintController.HintFound += OnHintFound;
        }

        private void OnDisable()
        {
            GamePlayEvent.GameLose -= OnGameLose;
            GamePlayEvent.GameWin -= OnGameWin;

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
                _cards[id1].SetHint(true);

            if (_cards[id2] != null)
                _cards[id2].SetHint(true);
        }

        #endregion

        [Button]
        public void GenerateLevel()
        {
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
            _levelData = generator.Generate(_config, _center.position);

            if (_levelData == null ||
                _levelData.tiles == null ||
                _levelData.tiles.Count == 0)
            {
                Debug.LogError("Level generation failed or returned no tiles.");
                return;
            }

            // Validation is diagnostic only. A failed validation does
            // not prevent the generated board from being spawned.
            bool isValid = Validator.Validate(_levelData);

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
                    0f
                );

                Card card = Instantiate(
                    _cardPrefab,
                    position,
                    Quaternion.identity,
                    _center
                );

                card.Initialize(
                    tile,
                    collection.GetCardInfo(tile.faceId).image,
                    tile.layer
                );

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

        public void OnTileClicked(Card card)
        {
            if (card == null || _removed == null)
                return;

            int index = card.data.id;

            if (index < 0 || index >= _removed.Length || _removed[index])
                return;

            if (!Rules.IsFree(
                index,
                _levelData.tiles,
                _removed,
                _geometry))
            {
                Debug.Log("Tile is blocked!");
                return;
            }

            _pendingController.AddCard(card);
        }

        public void SelectTile(int index)
        {
            if (_removed == null || index < 0 || index >= _removed.Length)
                return;

            _removed[index] = true;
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
                    card.SetHint(false);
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
                Random.Range(0, int.MaxValue),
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

                _cards[tile.id].Initialize(
                    tile,
                    collection.GetCardInfo(tile.faceId).image,
                    tile.layer
                );
            }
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
                0f
            );

            card.transform.DOKill();
            card.transform.DOMove(position, 0.3f);
        }

        public void Undo()
        {
            if (_pendingController != null)
                _pendingController.Undo();
        }
    }
}
