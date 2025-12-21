using System.Collections.Generic;
using UnityEngine;

namespace AceLand.Singleton
{
    [CreateAssetMenu(fileName = "Singleton Profile", menuName = "AceLand/Singleton Profile", order = 1)]
    public sealed class SingletonBuilderProfile : ScriptableObject
    {
        [SerializeReference] private List<SingletonBehaviour> singletons;

        public IEnumerable<SingletonBehaviour> Singletons => singletons;
        public int Count => singletons.Count;
    }
}
