using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shooting : MonoBehaviour
{
    public float damage = 10f;
    public float range = 100f;
    public Camera fpsCam;
    public ParticleSystem muzzleFlash;
    public GameObject impactEffect;
    public AudioSource tiro;

    public int maxAmmo = 30;
    int currentAmmo;
    public float reloadTime = 1.5f;
    bool isReloading = false;

    public float zoomFOV = 40f;
    float normalFOV;
    public float zoomSpeed = 10f;

    public float impactForce = 15f; // força de empurrão no impacto

    void Start()
    {
        currentAmmo = maxAmmo;
        normalFOV = fpsCam.fieldOfView;
    }

    void Update()
    {
        if (isReloading)
        {
            return;
        }

        // Atirar (mouse esquerdo)
        if (Input.GetMouseButtonDown(0) && currentAmmo > 0)
        {
            tiro.Play();
            Shoot();
        }

        // Recarregar (R)
        if (Input.GetKeyDown(KeyCode.R))
        {
            StartCoroutine(Reload());
        }

        // Mira (mouse direito)
        if (Input.GetMouseButton(1))
        {
            fpsCam.fieldOfView = Mathf.Lerp(fpsCam.fieldOfView, zoomFOV, Time.deltaTime * zoomSpeed);
        }
        else
        {
            fpsCam.fieldOfView = Mathf.Lerp(fpsCam.fieldOfView, normalFOV, Time.deltaTime * zoomSpeed);
        }
    }

    IEnumerator Reload()
    {
        isReloading = true;
        yield return new WaitForSeconds(reloadTime);
        currentAmmo = maxAmmo;
        isReloading = false;
    }

    void Shoot()
    {
        muzzleFlash.Play();
        currentAmmo--;

        RaycastHit hit;
        if (Physics.Raycast(fpsCam.transform.position, fpsCam.transform.forward, out hit, range))
        {
            Enemy enemy = hit.transform.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }

            // 💥 Adiciona força de impacto em objetos com Rigidbody
            Rigidbody rb = hit.collider.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.AddForce(fpsCam.transform.forward * impactForce, ForceMode.Impulse);
            }

            GameObject impact = Instantiate(impactEffect, hit.point, Quaternion.LookRotation(hit.normal));
            Destroy(impact, 2f);
        }
    }
}

