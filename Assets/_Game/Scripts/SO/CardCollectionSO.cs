using UnityEngine;

[CreateAssetMenu(fileName = "CardCollectionSO", menuName = "Scriptable Objects/CardCollectionSO")]
public class CardCollectionSO : ScriptableObject
{
    [SerializeField] Sprite[] _cardImgList;
    CardInfo[] _cardList;
    public CardInfo[] cardList => _cardList;
    private void OnEnable()
    {
        _cardList = new CardInfo[_cardImgList.Length];
        for (int i = 0; i < _cardImgList.Length; i++)
        {
            CardInfo info = new CardInfo(i, _cardImgList[i]);
            _cardList[i] = info;
        }
    }
    public CardInfo GetCardInfo(int id)
    {
        return _cardList[id];
    }
    public CardInfo GetRandomCardInfo()
    {
        return GetCardInfo(Random.Range(0, _cardList.Length));
    }
}
public class CardInfo
{
    int _id;
    public int id => _id;
    Sprite _image;
    public Sprite image => _image;
    public CardInfo(int id, Sprite image)
    {
        _id = id;
        _image = image;
    }
}