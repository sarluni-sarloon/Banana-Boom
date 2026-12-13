using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathZone : MonoBehaviour
{
    //dano continuo (agua): la vida baja de forma gradual mientras el jugador siga dentro.
    //2.5 por segundo = el ritmo que tenia el agua (5 cada 2 s): un jugador de 50 de vida muere tras unos 20 s.
    //El jugador solo muere cuando su vida llega a 0 (lo decide PlayerControler.TakeDamage).
    [SerializeField] private float damagePerSecond = 2.5f;

    //cada cuanto se aplica el dano acumulado (0 = en cada frame). El dano es proporcional al tiempo
    //transcurrido, asi que el ritmo no depende de este valor. Se aplica en pasos cortos para que la
    //barra de vida baje con suavidad; el dano continuo no instancia el hitEffect (TakeDamage con false).
    [SerializeField] private float damageInterval = 0.1f;

    //un jugador puede tener varios colliders: se cuenta cuantos estan dentro para aplicar un solo dano
    private class Victim
    {
        public int colliders;
        public Coroutine routine;
    }

    private readonly Dictionary<PlayerControler, Victim> victims = new Dictionary<PlayerControler, Victim>();

    private void OnTriggerEnter(Collider other)
    {
        PlayerControler player = other.GetComponentInParent<PlayerControler>();

        if (player == null)
            return;

        if (!victims.TryGetValue(player, out Victim victim))
        {
            victim = new Victim();
            victims.Add(player, victim);
            victim.routine = StartCoroutine(DamageOverTime(player));
        }

        victim.colliders++;
    }

    private void OnTriggerExit(Collider other)
    {
        PlayerControler player = other.GetComponentInParent<PlayerControler>();

        if (player == null || !victims.TryGetValue(player, out Victim victim))
            return;

        victim.colliders--;

        if (victim.colliders > 0)
            return;

        //el jugador salio de la zona: deja de recibir dano
        if (victim.routine != null)
            StopCoroutine(victim.routine);

        victims.Remove(player);
    }

    private void OnDisable()
    {
        //las corrutinas se detienen solas al desactivar; solo se limpia el registro
        victims.Clear();
    }

    private IEnumerator DamageOverTime(PlayerControler player)
    {
        float elapsed = 0f;

        while (player != null && !player.IsDead)
        {
            yield return null;

            //el jugador pudo morir o destruirse mientras esperaba
            if (player == null || player.IsDead)
                break;

            elapsed += Time.deltaTime;

            if (elapsed < damageInterval)
                continue;

            player.TakeDamage(damagePerSecond * elapsed, false);
            elapsed = 0f;
        }

        victims.Remove(player);
    }
}
