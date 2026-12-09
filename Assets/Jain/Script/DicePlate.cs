using System.Collections;
using UnityEngine;
using static Codice.Client.Common.EventTracking.TrackFeatureUseEvent.Features.DesktopGUI.Filters;

namespace Jain
{
    public class DicePlate : MonoBehaviour
    {
        public GameObject dice;

        void Start()
        {
            
        }

        void Update()
        {
            
        }

        private void OnTriggerStay(Collider other)
        {
            Dice dice = GameObject.Find("Dice").GetComponent<Dice>();
            Card card = GameObject.Find("Card").GetComponent<Card>();

            if (dice.isStopped == true)
            {
                switch (other.name)
                {
                    case "1":
                        card.diceNum = 2;
                        break;
                    case "2":
                        card.diceNum = 1;
                        break;
                    case "3":
                        card.diceNum = 4;
                        break;
                    case "4":
                        card.diceNum = 3;
                        break;
                    case "5":
                        card.diceNum = 6;
                        break;
                    case "6":
                        card.diceNum = 5;
                        break;
                }
            }
        }
    }
}
