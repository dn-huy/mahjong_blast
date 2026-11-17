using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Test
{
    public class UITest : MonoBehaviour
    {
        [SerializeField] PanelTest _panelTest;
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
                _panelTest.ShowImmediately();
            if (Input.GetKeyDown(KeyCode.KeypadEnter))
                _panelTest.Hide();
        }
    }
}
