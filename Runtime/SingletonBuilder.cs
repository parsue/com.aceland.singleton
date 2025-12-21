using System;
using System.Collections.Generic;
using UnityEngine;
using ZLinq;

namespace AceLand.Singleton
{
    public enum SingletonsExitBehaviour
    {
        None, KillAllSingletonObjects, 
    }
    
    [AddComponentMenu("AceLand/Tool/Singleton Builder")]
    public class SingletonBuilder : MonoBehaviour
    {
        [Header("Setting")]
        [SerializeField] private SingletonBuilderProfile profile;
        private readonly List<string> _existingSingletons = new();

        [Header("Scene")]
        [SerializeField] private SingletonsExitBehaviour exitBehaviour;
        
        private void Awake()
        {
            HandleExistingSingletons();
            BuildNewSingletons();
            Finalization();
        }

        private void OnDestroy()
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

            var singletons = FindObjectsByType(typeof(SingletonBehaviour), FindObjectsSortMode.None)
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
