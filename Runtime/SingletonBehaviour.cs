using UnityEngine;

namespace AceLand.Singleton
{
    public abstract class SingletonBehaviour : MonoBehaviour
    {
        public virtual void SceneInit()
        {
            // noop
        }
    }
    
    public abstract class SingletonBehaviour<T> : SingletonBehaviour
        where T : SingletonBehaviour<T>
    {
        public static T Instance { get; private set; }

        protected virtual void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = GetComponent<T>();
            transform.SetParent(null);
            DontDestroyOnLoad(this);
        }

        protected virtual void OnDestroy()
        {
            Instance = null;
        }
    }
}
