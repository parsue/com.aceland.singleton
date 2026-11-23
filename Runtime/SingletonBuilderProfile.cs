using System.Collections.Generic;
using UnityEngine;

namespace AceLand.Singleton
{
    [CreateAssetMenu(fileName = "Singleton Profile", menuName = "AceLand/Singleton Profile", order = 1)]
    public sealed class SingletonBuilderProfile : ScriptableObject
    {
        [SerializeReference] private List<MonoSingleton> singletons;

        public IEnumerable<MonoSingleton> Singletons => singletons;
        public int Count => singletons.Count;
    }
}
