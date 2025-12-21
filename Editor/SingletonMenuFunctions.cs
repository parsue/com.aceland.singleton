using UnityEditor;
using UnityEngine;

namespace AceLand.Singleton.Editor
{
    public static class SingletonMenuFunctions
    {
        [MenuItem("GameObject/AceLand/Create Singleton Builder")]
        private static void CreateSingletonBuilder(MenuCommand menuCommand)
        {
            var go = new GameObject("Singleton Builder");
            go.AddComponent<SingletonBuilder>();
            GameObjectUtility.SetParentAndAlign(go, menuCommand.context as GameObject);

            Undo.RegisterCreatedObjectUndo(go, "Create " + go.name);
            Selection.activeObject = go;
        }
    }
}