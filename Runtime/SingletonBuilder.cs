using System;
using System.Collections.Generic;
using UnityEngine;

namespace AceLand.Singleton
{
    [AddComponentMenu("AceLand/Tool/Singleton Builder")]
    public class SingletonBuilder : MonoBehaviour
    {
        protected enum SingletonsExitBehaviour { None, KillAllSingletonObjects }
        protected enum InitialMode { Awake, OnEnable }
        
        [Header("Setting")]
        [SerializeField] protected InitialMode initialMode;
        [SerializeField] protected SingletonBuilderProfile profile;
        
        [Header("Scene")]
        [SerializeField] protected SingletonsExitBehaviour exitBehaviour;
        
        [Header("Log")]
        [SerializeField] protected bool enableLog = true;
        
        private readonly List<string> _existingSingletons = new();

        protected virtual void Awake()
        {
            if (initialMode is not InitialMode.Awake) return;
            Initial();
        }
        
        protected virtual void OnEnable()
        {
            if (initialMode is not InitialMode.OnEnable) return;
            Initial();
        }

        protected virtual void OnDestroy()
        {
            switch (exitBehaviour)
            {
                case SingletonsExitBehaviour.None:
                    break;
                case SingletonsExitBehaviour.KillAllSingletonObjects:
                    RemoveSingletonsInProfile();
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        protected virtual void OnBeforeInitial()
        {
            
        }

        protected virtual void OnAfterInitial()
        {
            
        }

        protected virtual GameObject SpawnPrefab(GameObject prefab)
        {
            var obj = Instantiate(prefab);
            return obj;
        }

        private void Initial()
        {
            OnBeforeInitial();
            HandleExistingSingletons();
            BuildNewSingletons();
            Finalization();
            OnAfterInitial();
        }
        
        private void RemoveSingletonsInProfile()
        {
            foreach (var singleton in profile.Singletons)
            {
                var go = GameObject.Find(singleton.gameObject.name);
                if (!go) continue;
                
                Destroy(go);
                if (enableLog)
                    Debug.Log($"<b>[Singleton Builder]</b> {name} is destroyed");
            }
        }

        private void HandleExistingSingletons()
        {
            _existingSingletons.Clear();

            if (FindObjectsByType(typeof(MonoSingleton)) is not MonoSingleton[] singletons ||
                singletons.Length == 0) return;
            
            foreach (var singleton in singletons)
                _existingSingletons.Add(singleton.gameObject.name);
        }

        private void BuildNewSingletons()
        {
            foreach (var singleton in profile.Singletons)
            {
                if (!singleton)
                {
                    Debug.LogError("<b>[Singleton Builder]</b> Invalid Singleton is found in list");
                    continue;
                }
                
                if (_existingSingletons.Contains(singleton.gameObject.name))
                {
                    singleton.SceneInit();
                    if (enableLog)
                        Debug.Log($"<b>[Singleton Builder]</b> {singleton.gameObject.name} is existed and initialized.");
                    continue;
                }

                var objectName = singleton.gameObject.name;
                var singletonObj = SpawnPrefab(singleton.gameObject);
                singletonObj.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                singletonObj.transform.SetParent(null);
                singletonObj.name = objectName;
                singletonObj.GetComponent<MonoSingleton>().SceneInit();
                _existingSingletons.Add(objectName);
                
                if (enableLog)
                    Debug.Log($"<b>[Singleton Builder]</b> {singletonObj.name} is instantiated and initialized.");
            }
        }

        private void Finalization()
        {
            if (enableLog) 
                Debug.Log("<b>[Singleton Builder]</b> All Singletons is Loaded.");
        }
    }
}