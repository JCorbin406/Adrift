using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class DamageDealer : MonoBehaviour
{
    bool canDealDamage;
    List<GameObject> hasDealtDamage;

    public float weaponLength;
    public float weaponDamage = 20;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        canDealDamage = false;
        hasDealtDamage = new List<GameObject>();
    }

    // Update is called once per frame
    void Update()
    {
        if (canDealDamage)
        {
            int layerMask = 1 << 9;

            RaycastHit[] hits = Physics.RaycastAll(transform.position, -transform.up, weaponLength, layerMask);
            foreach (var hit in hits)
            {
                GameObject hitObject = hit.transform.gameObject;

                if (!hasDealtDamage.Contains(hitObject) && hitObject.CompareTag("Enemy"))
                {
                    //// Try to get the Combat component and call dealDamage
                    var combatComponent = hitObject.GetComponent<Combat>();
                    if (combatComponent != null)
                    {
                        //combatComponent.dealDamage();
                    //add the hit sound effect
                        hasDealtDamage.Add(hitObject);
                        Debug.Log($"Dealt {weaponDamage} damage to {hitObject.name}");
                    }
                    else
                    {
                        Debug.LogWarning($"{hitObject.name} has 'Enemy' tag but no Combat component.");
                    }
                }
            }
        }

        if (hasDealtDamage.Count > 0)
        {
            for (int i = 0; i < hasDealtDamage.Count; i++)
            {
                if (hasDealtDamage[i].layer == LayerMask.NameToLayer("Enemy"))
                {
                    Debug.Log("Player has detected the Spider");
                    Combat spiderCombat = hasDealtDamage[i].GetComponent<Combat>();
                    Debug.Log("Init weapon damage: " + weaponDamage);
                    //spiderCombat.SpiderTakeDamage(weaponDamage);
                }
            }
        }

    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, transform.position - transform.up * weaponLength);
    }
}