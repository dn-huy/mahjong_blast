using Base;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Test
{
    public class TestBaseData : BaseData<TestBaseData>
    {
        public int TestNum;
        public TestBaseData()
        {
            TestNum = 0;
        }
        protected override void Load()
        {
            TestBaseData data = GetData();//if data not exist code will throw here and get construct data instead
            TestNum = data.TestNum;
        }
    }
}
