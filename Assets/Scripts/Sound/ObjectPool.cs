using UnityEngine;
using UnityEngine.Pool;

public class ObjectPool : MonoBehaviour
{
    public GameObject prefab;
    // Чи буде видавати помилки, якщо намагаються отримати доступ до вже активованного об'єкту
    public bool collectionChecks = true;
    public int maxPoolSize = 10;

    private IObjectPool<GameObject> m_Pool;

    public int leftObjectsToCreate = 10;

    public IObjectPool<GameObject> Pool
    {
        get
        {
            if (m_Pool == null)// перевіряє чи він пустий, якщо так, то створює
            {
                m_Pool = new ObjectPool<GameObject>(
                    createFunc:CreatePooledItem,
                    actionOnGet:OnTakeFromPool,
                    actionOnRelease:OnReturnedToPool,
                    actionOnDestroy:OnDestroyPoolObject,
                    collectionCheck: collectionChecks,
                    defaultCapacity:5,
                    maxSize:maxPoolSize
                );
                
            }
        
            return m_Pool;//Якщо не пустий, то повертаємо існуючий
        }
    }
    //Створення
    public GameObject CreatePooledItem()
    {
        leftObjectsToCreate--;
        GameObject go = Instantiate(prefab);
        go.SetActive(false);
        go.transform.parent = gameObject.transform;
        return go;
    }
    //Деактивація
    public void OnReturnedToPool(GameObject system)
    {
        system.gameObject.SetActive(false);
    }
    //Активація
    public void OnTakeFromPool(GameObject system)
    {
        system.gameObject.SetActive(true);
    }
    //Знищення
    public void OnDestroyPoolObject(GameObject system)
    {
        leftObjectsToCreate++;
        Destroy(system.gameObject);
    }
}
