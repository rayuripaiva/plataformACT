using UnityEngine;

namespace Assets.Scripts.EBAC.Core
{

    public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
    {
        private static T instance;
        public void Awake()
        {
            if (instance == null)
                instance = GetComponent<T>();
            else
                Destroy(gameObject);

        }
    }
}