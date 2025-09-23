using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RPGGameController : MonoBehaviour
{
    public List<Character> characters = new List<Character>();
    public List<Character> enemys = new List<Character>();
    
    private List<Attack> currentAttacks = new List<Attack>();

    public TextMeshProUGUI textInstructions;

    private Character selectedCharacter;
    private Attack selectedAttack;
    
    public GameObject panelButtonsSelection;

    public GameObject panelCharacters;
    public GameObject panelEnemys;
    
    public Button buttonContinueText;

    private void Start()
    {
        StartRound();
    }

    private void StartRound()
    {
        SetAttacks(characters[0].attacks);
        selectedCharacter = characters[0];

        textInstructions.text = "Selecciona el ataque que quieres usar";
        
        SetCharacters();
        SetEnemys();

        if (characters.Count > 1)
        {
            SetButtons(characters.Select(c => c.name).ToList(), (index) =>
            {
                SelectCharacter(index);
            });
            
            textInstructions.text = "Selecciona el personaje que quieres usar";

            return;
        }
        
        SetButtons(characters[0].attacks.Select(c => c.name).ToList(), (index) =>
        {
            SelectAttack(index);
        });
    }

    private void SetCharacters()
    {
        for (int i = 0; i < panelCharacters.transform.childCount; i++)
            panelCharacters.transform.GetChild(i).gameObject.SetActive(false);
        
        for (int i = 0; i < characters.Count; i++)
            panelCharacters.transform.GetChild(i).gameObject.SetActive(true);
    }
    
    private void SetEnemys()
    {
        for (int i = 0; i < panelEnemys.transform.childCount; i++)
            panelEnemys.transform.GetChild(i).gameObject.SetActive(false);
        
        for (int i = 0; i < enemys.Count; i++)
            panelEnemys.transform.GetChild(i).gameObject.SetActive(true);
    }

    public void SelectCharacter(int indexCharacter)
    {
        selectedCharacter = characters[indexCharacter];
        
        SetAttacks(selectedCharacter.attacks);
    }

    private void SetAttacks(List<Attack> attacks)
    {
        textInstructions.text = "Selecciona el ataque que quieres usar";
        
        currentAttacks = new List<Attack>(attacks);
        
        SetButtons(attacks.Select(a => a.name).ToList(), index =>
        {
            SelectAttack(index);
        });
    }

    private void SelectAttack(int indexAttack)
    {
        selectedAttack = currentAttacks[indexAttack];

        if (enemys.Count <= 1)
        {
            AttackEnemy(0);
            return;
        }

        textInstructions.text = "Selecciona al enemigo que quieres atacar";
        
        SetButtons(enemys.Select(e => e.name).ToList(), index =>
        {
            SelectEnemy(index);
        });
    }

    private void SelectEnemy(int indexEnemy)
    {
        AttackEnemy(indexEnemy);
    }

    private void AttackEnemy(int indexEnemy)
    {
        enemys[indexEnemy].currentHealth -= (selectedAttack.damage + selectedCharacter.baseAttackPower);
        PlayAnimationAttackPlayer(
            panelEnemys.transform.GetChild(indexEnemy).transform.GetChild(0).GetChild(0).GetComponent<Image>(),
            enemys[indexEnemy].currentHealth, enemys[indexEnemy].baseHealth);
    }

    private void PlayAnimationAttackPlayer(Image enemyLifeBar, float currentHealth, float baseHealth)
    {
        enemyLifeBar.DOFillAmount(currentHealth/baseHealth, 0.3f);

        panelButtonsSelection.SetActive(false);
        textInstructions.text = "Has atacado correctamente";
        
        SetFunctionContinueTextButton(() =>
        {
            panelButtonsSelection.SetActive(true);
            StartRound();
        });
    }
    
    private void SetButtons(List<string> texts, Action<int> callback)
    {
        for (int j = 0; j < panelButtonsSelection.transform.childCount; j++)
        {
            for (int i = 0; i < panelButtonsSelection.transform.GetChild(j).childCount; i++)
            {
                panelButtonsSelection.transform.GetChild(j).transform.GetChild(i).gameObject.SetActive(false);
                int index = i;
                Button button = panelButtonsSelection.transform.GetChild(j).transform.GetChild(i)
                    .GetComponent<Button>();
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(() => callback.Invoke(index));
            }
            panelButtonsSelection.transform.GetChild(j).gameObject.SetActive(false);
        }

        int count = 0;
        
        panelButtonsSelection.transform.GetChild(0).gameObject.SetActive(true);
        
        for (int i = 0; i < panelButtonsSelection.transform.GetChild(0).childCount; i++)
        {
            if (count >= texts.Count) break;
            
            panelButtonsSelection.transform.GetChild(0).transform.GetChild(i).gameObject.SetActive(true);
            panelButtonsSelection.transform.GetChild(0).transform.GetChild(i).GetComponentInChildren<TextMeshProUGUI>().text =
                texts[count];
            count++;
        }
        
        if (texts.Count <= 2) return; 
        
        panelButtonsSelection.transform.GetChild(1).gameObject.SetActive(true);
        
        for (int i = 0; i < panelButtonsSelection.transform.GetChild(1).childCount; i++)
        {
            if (count >= texts.Count) break;
            
            panelButtonsSelection.transform.GetChild(1).transform.GetChild(i).gameObject.SetActive(true);
            panelButtonsSelection.transform.GetChild(1).transform.GetChild(i).GetComponentInChildren<TextMeshProUGUI>().text =
                texts[count];
            count++;
        }
    }

    private void SetFunctionContinueTextButton(Action callback)
    {
        buttonContinueText.onClick.RemoveAllListeners();
        buttonContinueText.onClick.AddListener(() => callback.Invoke());
    }
}

[Serializable]
public class Character
{
    public string name;
    public float baseHealth;
    public float currentHealth;
    public float baseAttackPower;
    public float baseVelocity;

    public List<ObjectCharacter> objects = new List<ObjectCharacter>();
    public List<Attack> attacks = new List<Attack>();
}

[Serializable]
public class ObjectCharacter
{
    public string name;
    public TypeObject type;
    public float bonus;

    public enum TypeObject
    {
        WEAPON,
        ARMOR
    }
}

[Serializable]
public class Attack
{
    public string name;
    public float damage;
}