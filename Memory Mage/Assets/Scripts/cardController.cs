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

    GameObject firstSelected;
    GameObject secondSelected;

    public bool isCheckingMatch = false; // Flag to prevent selecting more than two cards at a time

    int matchCount = 0; // Counter to keep track of the number of matches found

    public spellManager spellManager; // Reference to the spellManager script
    public enemySpawner enemySpawner; // Reference to the enemySpawner script
    public hapticFeedback hapticFeedback; // Reference to the hapticFeedback script
    public audioManager audioManager;

    public int totalTurns;
    public int totalMatches;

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

    // This method deletes all the cards in the gridTransform
    void DeleteCards()
    {
        foreach (Transform child in gridTransform)
        {
            Destroy(child.gameObject);
        }
    }

    // This method is called when a card is selected. It checks if the card is not already selected and calls the Show() method on the card to reveal it.
    public void SetCardSelected(card selectedCard)
    {
        if (selectedCard.isSelected == false)
        {
            selectedCard.Show();
            hapticFeedback.ShortVibration(); // Call the ShortVibration method in the hapticFeedback script
            audioManager.PlaySFX(audioManager.card);
            if (firstSelected == null)
            {
                firstSelected = selectedCard.gameObject;
            }
            else if (secondSelected == null)
            {
                secondSelected = selectedCard.gameObject;
                StartCoroutine(CheckMatch());
            }
        }
    }

    // This coroutine checks if the two selected cards match. If they do, it increments the match count and checks the type of the matched spell. If all matches are found, it deletes the cards and spawns new ones. If they don't match, it hides them again.
    IEnumerator CheckMatch()
    {
        isCheckingMatch = true; // Set the flag to prevent selecting more than two cards
        yield return new WaitForSeconds(1f); // Wait for 1 second before checking for a match
        if (firstSelected.GetComponent<card>().iconSprite == secondSelected.GetComponent<card>().iconSprite)
        {
            audioManager.PlaySFX(audioManager.match);
            matchCount++; // Increment the match count
            totalMatches++; // Increment the total matches counter
            SpellTypeCheck(); // Call the SpellTypeCheck method to check the type of the matched spell
            if (matchCount >= 6) 
            {
                DeleteCards(); // Delete all cards from the grid
                SpawnCards(); // Spawn new cards
                matchCount = 0; // Reset the match count for the next round
            }
        }
        else
        {
            // If the two selected cards do not match, hide them again
            audioManager.PlaySFX(audioManager.incorrect);
            firstSelected.GetComponent<card>().Hide();
            secondSelected.GetComponent<card>().Hide();
            EndTurn(); // Call the EndTurn method to reset the selected cards and increment the turn counter
        }
    }

    void SpellTypeCheck() 
    {
        if (firstSelected != null) 
        {
            if (firstSelected.CompareTag("Fire")) 
            {
                spellManager.CastFireSpell(); // Call the CastFireSpell method in the spellManager script
            } 
            else if (firstSelected.CompareTag("Frost")) 
            {
                spellManager.CastFrostSpell(); // Call the CastFrostSpell method in the spellManager script
            } 
            else if (firstSelected.CompareTag("Heal")) 
            {
                spellManager.CastHealSpell(); // Call the CastHealSpell method in the spellManager script
            }
            else if (firstSelected.CompareTag("Poison"))
            {
                spellManager.CastPoisonSpell(); // Call the CastPoisonSpell method in the spellManager script
            }
            else if (firstSelected.CompareTag("Acid"))
            {
                spellManager.CastAcidSpell(); // Call the CastAcidSpell method in the spellManager script
            }
            else if (firstSelected.CompareTag("Vamp"))
            {
                spellManager.CastVampSpell(); // Call the CastVampSpell method in the spellManager script
            }
            else if (firstSelected.CompareTag("Shield"))
            {
                spellManager.CastShieldSpell(); // Call the CastShieldSpell method in the spellManager script
            }
            else if (firstSelected.CompareTag("Earth"))
            {
                spellManager.CastEarthSpell(); // Call the CastEarthSpell method in the spellManager script
            }
            else if (firstSelected.CompareTag("Psychic"))
            {
                spellManager.CastPsychicSpell(); // Call the CastPsychicSpell method in the spellManager script
            }
        }
    }

    public void EndTurn() 
    {
        // Reset the selected cards for the next turn
        enemySpawner.enemy.turnCounter--; // Decrement the enemy's turn counter after each match check
        totalTurns++; // Increment the total turns counter
        if (enemySpawner.enemy.isPoisoned)
        {
            enemySpawner.enemy.TakePoisonDamage(); // Apply poison damage if the enemy is poisoned
        }
        firstSelected = null;
        secondSelected = null;
        isCheckingMatch = false; // Reset the flag to allow selecting cards again
    }
}
