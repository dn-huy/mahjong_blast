
using System;
using System.Collections.Generic;
using UnityEngine;

namespace GamePlay
{
    public class HintController : MonoBehaviour
    {
        private HintResult currentHint;

        private List<Tile> indexedTiles;
        private Geometry.GeometryIndex geometry;

        private readonly HintSystem.Workspace workspace =
            new HintSystem.Workspace();

        public bool HasHint { get; private set; }

        public event Action<int, int> HintFound;
        public event Action OnNoHint;
        public event Action OnHintCleared;

        public void ShowHint(List<Tile> tiles, bool[] removed)
        {
            ClearHint();

            if (tiles == null ||
                removed == null ||
                tiles.Count != removed.Length)
            {
                HasHint = false;
                OnNoHint?.Invoke();
                return;
            }

            // Chỉ tạo lại index khi board thay đổi.
            if (indexedTiles != tiles || geometry == null)
            {
                indexedTiles = tiles;
                geometry = Geometry.CreateIndex(tiles);
            }

            if (!HintSystem.TryGetHint(
                tiles,
                removed,
                geometry,
                workspace,
                out currentHint))
            {
                HasHint = false;
                OnNoHint?.Invoke();
                return;
            }

            HasHint = true;

            HintFound?.Invoke(
                currentHint.firstIndex,
                currentHint.secondIndex
            );
            GlobalObject.instance.dataManager.gameData.boosterHintCount--;
            GamePlayEvent.ActiveBooster?.Invoke();
        }

        public void ClearHint()
        {
            if (!HasHint)
                return;

            HasHint = false;
            currentHint = new HintResult(-1, -1);

            OnHintCleared?.Invoke();
        }
        public bool GetHint(List<Tile> tiles, bool[] removed, out HintResult hint)
        {
            if (indexedTiles != tiles || geometry == null)
            {
                indexedTiles = tiles;
                geometry = Geometry.CreateIndex(tiles);
            }

            return HintSystem.TryGetHint(
                tiles,
                removed,
                geometry,
                workspace,
                out hint);
        }
        public HintResult GetCurrentHint()
        {
            return currentHint;
        }
    }
}
