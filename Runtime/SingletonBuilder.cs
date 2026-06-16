using System;
using System.Collections.Generic;
using UnityEngine;
using ZLinq;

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
                if (go == null) continue;
                
                Destroy(go);
                Debug.Log($"{name} is destroyed");
            }
        }

        private void HandleExistingSingletons()
        {
            _existingSingletons.Clear();

            var singletons = FindObjectsByType(typeof(SingletonBehaviour))
                .AsValueEnumerable()
                .Cast<SingletonBehaviour>();
            foreach (var singleton in singletons)
                _existingSingletons.Add(singleton.gameObject.name);
        }

        private void BuildNewSingletons()
        {
            foreach (var singleton in profile.Singletons)
            {
                if (singleton == null)
                {
                    Debug.LogWarning($"Null Singleton is found in list");
                    continue;
                }
                if (_existingSingletons.Contains(singleton.gameObject.name))
                {
                    singleton.SceneInit();
                    Debug.Log($"{singleton.gameObject.name} is existed and initialized.");
                    continue;
                }

                var singletonObj = Instantiate(singleton.gameObject, Vector3.zero, Quaternion.identity, null);
                var objectName = singleton.gameObject.name;
                singletonObj.name = objectName;
                singletonObj.GetComponent<SingletonBehaviour>().SceneInit();
                _existingSingletons.Add(objectName);
                Debug.Log($"{singletonObj.name} is instantiated and initialized.");
            }
        }

        private static void Finalization()
        {
            Debug.Log("All Singletons is Loaded.");
        }
    }
}