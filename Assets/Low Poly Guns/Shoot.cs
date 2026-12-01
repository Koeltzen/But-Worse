using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using JetBrains.Annotations;

public class Shooting : MonoBehaviour
{
    //stats
    public float fireRate;
    public float range;
    public float reloadTime;
    public float timeBetweenShots;

    public AudioSource reloadSound;
    public AudioClip soundclipreload;
    public AudioSource shootsource;
    public AudioClip shootsound;

    public int damage;
    public int magazineSize;
    public int bulletsPerTap;
    private int bulletsLeft;
    private int bulletsShot; 
    
    public bool allowButtonHold;
    private bool shooting;
    private bool readyToShoot;
    private bool reloading;

    //refrences
    public Camera fpsCam;
    public Transform attackPoint;
    private RaycastHit rayHit;
    public LayerMask whatIsEnemy;

    //graphics
    public ParticleSystem muzzleFlash;
    public TextMeshProUGUI text;

    private void Awake()
    {
        bulletsLeft = magazineSize;
        readyToShoot = true;
        reloadSound = GetComponent<AudioSource>();
        shootsource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        MyInput();

        //tekst til antal bullets tilbage
        text.SetText(bulletsLeft + "/" + magazineSize);
        
    }

    private void MyInput()
    {
        if (allowButtonHold)
            shooting = Mouse.current.leftButton.isPressed;
        else
            shooting = Mouse.current.leftButton.wasPressedThisFrame;

        if (Keyboard.current.rKey.wasPressedThisFrame && bulletsLeft < magazineSize && !reloading)
            Reload();

        //shoot
        if (readyToShoot && shooting && !reloading && bulletsLeft > 0)
        {
            Shoot();
            Debug.Log(Mouse.current);

        }
    }

    private void Shoot()
    {
        readyToShoot = false;
        if (shootsource != null && shootsound != null)
            {
                shootsource.PlayOneShot(shootsound);
            }
        //raycast
        if (Physics.Raycast(fpsCam.transform.position, fpsCam.transform.forward, out rayHit, range, whatIsEnemy))
            {

                if (rayHit.collider.CompareTag("Enemy"))
                {
                    Zombie enemy = rayHit.collider.GetComponent<Zombie>();

                    if (enemy != null)
                    {
                        enemy.TakeDamage(damage);
                        Debug.Log("Enemy took damage!");
                    }

                }
            }

        muzzleFlash.Play();

        bulletsLeft--;
        Invoke("resetShot", fireRate);
    }

    private void resetShot()
    {
        readyToShoot = true;
    }

    private void Reload()
    {
        reloading = true;

        reloadSound.clip = soundclipreload;
        reloadSound.Play();

        Invoke("ReloadFinished", reloadTime);
    }

    private void ReloadFinished()
    {
        bulletsLeft = magazineSize;
        reloading = false;
    }
}