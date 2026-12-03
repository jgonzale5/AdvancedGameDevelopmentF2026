using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class ShootingScript : NetworkBehaviour
{
    //The prefab of the projectile we'll be shooting
    [SerializeField] private Rigidbody projectilePrefab;
    //The force with which we'll throw the projectile
    [SerializeField] private float projectileForce = 100f;

    //private void Update()
    //{
    //    Vector2 dir = Vector2.zero;

    //    if (Input.GetKeyDown(KeyCode.RightArrow))
    //        dir.x += 1;
    //    if (Input.GetKeyDown(KeyCode.LeftArrow))
    //        dir.x -= 1;
    //    if (Input.GetKeyDown(KeyCode.UpArrow))
    //        dir.y += 1;
    //    if (Input.GetKeyDown(KeyCode.DownArrow))
    //        dir.y -= 1;

    //    if (dir.x != 0 || dir.y != 0)
    //    {
    //        Shoot(dir);
    //    }

    //}

    public void Shoot(InputAction.CallbackContext context)
    {
        Vector2 direction = context.ReadValue<Vector2>();
        //Spawn the object as a rigidbody so we don't need to use getcomponent
        Rigidbody projectile = Instantiate(projectilePrefab, this.transform.position, Quaternion.identity);
        //Add force to it in the specified direction
        projectile.AddForce(new Vector3(direction.x, 0.0f, direction.y) * projectileForce);
    }

    public void AskToShoot(InputAction.CallbackContext context)
    {
        if (IsOwner)
            ShootServerRpc(context.ReadValue<Vector2>());
    }

    [ServerRpc]
    public void ShootServerRpc(Vector2 direction)
    {
        if (IsServer)
            Debug.Log("Command received");

        SpawnBulletClientRpc(direction, transform.position, Quaternion.identity);
    }

    [ClientRpc]
    public void SpawnBulletClientRpc(Vector2 direction, Vector3 position, Quaternion rotation)
    {
        //Spawn the object as a rigidbody so we don't need to use getcomponent
        Rigidbody projectile = Instantiate(projectilePrefab, this.transform.position, Quaternion.identity);
        //Add force to it in the specified direction
        projectile.AddForce(new Vector3(direction.x, 0.0f, direction.y) * projectileForce);
    }
}
