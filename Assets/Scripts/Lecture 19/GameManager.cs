using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Lecture19
{

    public class GameManager : MonoBehaviour
    {
        public Player player;
        public HealthListener healthListener;

        void Start()
        {
            player.onHealthLoosed += GameOver;
            player.onHealthLoosed += healthListener.OnHealthLost;
        }

        public void GameOver()
        {
            Debug.Log("Game Over !!!");
        }
    }
}
