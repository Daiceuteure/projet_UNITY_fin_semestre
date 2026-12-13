using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Placez ce script sur la Caméra
/// La caméra ne DOIT PAS être en enfant du Player
/// Glissez le Player dans le champ Player dans l'Inspector
/// Optionnel mais pas mal : Créez un Layer "Player" et mettez ce Layer sur votre GameObject Player PUIS décochez ce Layer dans la liste CollisionLayers dans l'Inspector
/// </summary>

public class MouseLookCamera : MonoBehaviour
{
    public enum ViewMode { FirstPerson, ThirdPerson } // vous pouvez switch entre les deux modes avec la touche V

    [Header("Target")]
    [Tooltip("Player root. The mouse turns it left and right.")]
    [SerializeField] private Transform _player;
    [SerializeField] private ViewMode _mode = ViewMode.ThirdPerson;

    [Header("Mouse")]
    [SerializeField] private float _sensitivity = 0.15f;
    [SerializeField] private bool _invertY = false;
    [Range(-89f, 0f)] [SerializeField] private float _minPitch = -70f;
    [Range(0f, 89f)] [SerializeField] private float _maxPitch = 80f;

    [Header("First Person")]
    [SerializeField] private float _eyeHeight = 1.6f;

    [Header("Third Person")]
    [SerializeField] private float _pivotHeight = 1.5f;
    [SerializeField] private float _distance = 4f;
    [Tooltip("Sideways offset for an over-the-shoulder view. 0 = centered")]
    [SerializeField] private float _shoulderOffset = 0.5f;
    [Tooltip("Also turn the player with the camera in 3rd person.")]
    [SerializeField] private bool _rotatePlayerInThirdPerson = true;
    [Tooltip("What the camera bumps into. Leave the Player layer out")]
    [SerializeField] private LayerMask _collisionLayers = ~0;
    [SerializeField] private float _collisionRadius = 0.2f;

    private float yaw;   // left / right
    private float pitch; // up / down

    void Start()
    {
        if (_player != null) yaw = _player.eulerAngles.y;
        LockCursor(true); // on bloque le curseur au centre de l'écran pour pas qu'il sorte

        _mode = ViewMode.FirstPerson;
    }

    // LateUpdate s'execute après l'Update (là où le joueur bouge dans votre autre script)
    // si on ne faisait pas ça dans LateUpdate la camera serait en train de jitter, vous pouvez tester en transformant LateUpdate() par Update()
    void LateUpdate()
    {
        if (_player == null) return;

        HandleKeys();

        // on va lire les mouvements de la souris pour update l'angle de vue
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            Vector2 look = ReadMouseDelta() * _sensitivity;
            yaw += look.x;
            pitch += _invertY ? look.y : -look.y;
            pitch = Mathf.Clamp(pitch, _minPitch, _maxPitch);
        }

        Quaternion camRotation = Quaternion.Euler(pitch, yaw, 0f);
        Quaternion bodyRotation = Quaternion.Euler(0f, yaw, 0f);

        // on place la caméra en fonction des settings que vous avez settés dans l'Inspector, dépendant de si vous avez pris 1ere personne ou 3eme personne
        if (_mode == ViewMode.FirstPerson)
        {
            _player.rotation = bodyRotation;
            transform.SetPositionAndRotation(_player.position + Vector3.up * _eyeHeight, camRotation);
        }
        else
        {
            if (_rotatePlayerInThirdPerson) _player.rotation = bodyRotation;

            // on place la caméra à la bonne position en fonction de vos settings, hésitez pas à être en Play Mode et à jouer avec les settings dans l'Inspector
            // (n'oubliez pas de screenshot vos settings avant de quitter le Play Mode, ça ne se sauvegarde pas !!)
            Vector3 pivot = _player.position + Vector3.up * _pivotHeight;
            Vector3 offset = camRotation * new Vector3(_shoulderOffset, 0f, -_distance);
            float dist = offset.magnitude;
            Vector3 dir = offset / dist;

            // on empêche la caméra d'aller au travers des murs
            if (Physics.SphereCast(pivot, _collisionRadius, dir, out RaycastHit hit, dist, _collisionLayers, QueryTriggerInteraction.Ignore))
            {
                dist = hit.distance;
            }

            transform.SetPositionAndRotation(pivot + dir * dist, camRotation);
        }
    }

    Vector2 ReadMouseDelta()
    {
        return Mouse.current != null ? Mouse.current.delta.ReadValue() : Vector2.zero; // voilà un ptit raccourci de code ici qui s'appelle un "opérateur conditionnel ternaire" (rien que ça)

        /// <summary>
        /// 
        /// Son équivalent pas raccourci est :
        /// 
        /// if (Mouse.current != null)
        /// {
        ///     return Mouse.current.delta.ReadValue();
        /// }
        /// else
        /// {
        ///     return Vector2.zero;
        /// }
        ///
        /// l'opérateur ?: permet de faire tout ça en une ligne, c'est juste un tips, vous n'êtes pas obligé de faire comme ça
        /// </summary>
    }

    void HandleKeys()
    {
        var kb = Keyboard.current;
        var mouse = Mouse.current;
        bool escape = kb != null && kb.escapeKey.wasPressedThisFrame;
        bool toggle = kb != null && kb.vKey.wasPressedThisFrame;
        bool click = mouse != null && mouse.leftButton.wasPressedThisFrame;

        if (escape) LockCursor(false);
        else if (click) LockCursor(true);

        //if (toggle) _mode = _mode == ViewMode.FirstPerson ? ViewMode.ThirdPerson : ViewMode.FirstPerson;
    }

    // Permet de bloquer le curseur et de le rendre invisible
    void LockCursor(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked; // en programmation le ! signifie "l'inverse de" -> ici la visibilité du curseur est à l'inverse de si il est lock (il est lock car on joue ? Oui -> on le rend invisible    Non -> on le rend visible)
    }
}