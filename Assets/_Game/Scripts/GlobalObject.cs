using Base;
using UnityEngine;

public class GlobalObject : Singleton<GlobalObject>
{
    [SerializeField] LoadSceneManager _loadSceneManager;
    public LoadSceneManager loadSceneManager => _loadSceneManager;
    [SerializeField] BlockUIRaycast _blockUI;
    public BlockUIRaycast blockUI => _blockUI;
    [SerializeField] GlobalVariable _globalVariable;
    public GlobalVariable globalVariable => _globalVariable;
    [SerializeField] DataManager _dataManager;
    public DataManager dataManager => _dataManager;
    [SerializeField] LoadingScreen _loadingScreen;
    public LoadingScreen loadingScreen => _loadingScreen;
}
