using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System;
using Random = System.Random;

public class cardController : MonoBehaviour
{
    [SerializeField] GameObject[] cardPrefabs; // Array of card prefabs to choose from
    GameObject[] doubleChosenCards; // Array to hold the chosen cards (each card appears twice)

    public Transform gridTransform; // The parent transform where the cards will be instantiated

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnCards();
    }

    // This method shuffles the cardPrefabs array, selects 6 unique cards, duplicates them, and shuffles the resulting array of 12 cards
    void ShuffleCards()
    {
        Random random = new Random();
        GameObject[] chosenCards = cardPrefabs.OrderBy(x => random.Next()).Take(6).ToArray();
        doubleChosenCards = chosenCards.SelectMany(x => new GameObject[] { x, x }).OrderBy(x => random.Next()).ToArray();
    }

    // This method spawns the shuffled cards in the gridTransform
    void SpawnCards()
    {
        ShuffleCards();
        for (int i = 0; i < 12; i++)
        {
            GameObject card = Instantiate(doubleChosenCards[i], gridTransform);
            card.GetComponent<card>().cardController = this; // Set the cardController reference in the card script
        }
    }

    // This method is called when a card is selected. It checks if the card is not already selected and calls the Show() method on the card to reveal it.
    public void SetCardSelected(card selectedCard)
    {
        if (selectedCard.isSelected == false)
        {
            selectedCard.Show();
        }
    }
}
