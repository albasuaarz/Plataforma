using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Hero
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Fire : MonoBehaviour
    {
        private Vector2 _direction;
        private Vector2 _position;

        private Rigidbody2D _rigidbody2D;

        public Vector2 Direction
        {
            get => _direction;
            set => _direction = value;
        }

        public Vector2 Position
        {
            get => _position;
            set => _position = value;
        }

        private void Awake()
        {
            _rigidbody2D = GetComponent<Rigidbody2D>();
        }

        private void Start()
        {
            transform.position = _position;
            _rigidbody2D.linearVelocity = _direction;
        }

        private void OnBecameInvisible()
        {
            Destroy(gameObject);
        }
    }
}