using System.Collections.Generic;
using UnityEngine;

public class EnemieSpawner : MonoBehaviour, ICanDie
{
    [Tooltip("Trigger de la sala a la que pertenece este spawner.")]
    [SerializeField] private PlayerDiesEvent playerDiesEvent;
    [SerializeField] private List<PlayerEnterRoomEvent> roomTriggerList;
    [SerializeField] private List<Enemie> enemiePrefabList;
    [SerializeField, Min(1)] private int maxEnemieCount = 5;

    [SerializeField] private int Life = 10;

    private readonly List<Enemie> spawnedEnemieList = new();

    private void OnEnable()
    {
        if (roomTriggerList == null)
        {
            Debug.LogWarning($"{name}: falta asignar Room Trigger.", this);
            return;
        }
        playerDiesEvent.OnPlayerDies.AddListener(ResetSpawner);
        foreach (var item in roomTriggerList)
        {
            item.OnPlayerEnteredRoom.AddListener(SpawnNewEnemie);
        }
    }

    private void ResetSpawner()
    {
        this.Life = 10;
        this.maxEnemieCount = 5;
        this.enemiePrefabList.Clear();
        gameObject.GetComponent<SpriteRenderer>().enabled = true;
    }

    private void OnDisable()
    {
        if (roomTriggerList != null) foreach (var item in roomTriggerList)
        {
            item.OnPlayerEnteredRoom.RemoveListener(SpawnNewEnemie);
        }
        playerDiesEvent.OnPlayerDies.RemoveListener(ResetSpawner);
    }

    public void SpawnNewEnemie()
    {
        Debug.Log($"Spawn. Prefabs: {enemiePrefabList.Count}");
        if (enemiePrefabList.Count == 0 || !CanSpawnMoreEnemies()) return;

        Enemie prefab = enemiePrefabList[Random.Range(0, enemiePrefabList.Count)];
        Enemie enemie = Instantiate(prefab, transform.position, Quaternion.identity);
        enemie.Initialize();
        enemie.GetComponent<SpriteRenderer>().enabled = true;
        spawnedEnemieList.Add(enemie);
    }

    public void Hit(int damage)
    {
        if (Life <= 0) return;

        Life -= Mathf.Max(1, damage); // Hacemos un max para que almenos siempre quite 1
        Debug.Log($"{name} recibe un golpe. Vida: {Life}");

        if (Life <= 0)
            Die();
      }

    private bool CanSpawnMoreEnemies()
    {
        spawnedEnemieList.RemoveAll(e => e == null);
        return spawnedEnemieList.Count < maxEnemieCount;
    }

    public void Die()
    {
        gameObject.GetComponent<SpriteRenderer>().enabled = false;
    }
}