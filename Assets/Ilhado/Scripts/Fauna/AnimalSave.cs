using System;
using UnityEngine;

namespace Ilhado
{
    [Serializable]
    public class AnimalSave
    {
        public string id;
        public string name;
        public string owner;
        public int group;
        public Vector3 position;
        public float yaw;
        public Vector3 home;
        public float health;
        public float trust;
        public float fed;
        public float joy;
        public float age;
        public float product;
        public float carrying;
        public float breedRest;
        public int coat;
        public bool shorn;
        public bool saddled;
        public bool follows;
    }
}
