using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class PillarChangeSprite : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private Sprite[] _sprites;
    [SerializeField] private Light2D _light;
    private int _currentSpriteIndex = 0;
    private TimeCycleManager timeCycleManagerInstance;
    void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _light = GetComponent<Light2D>();
        timeCycleManagerInstance = TimeCycleManager.instance;
        timeCycleManagerInstance.onUpdateSprites.AddListener(ChangeSprite);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void ChangeSprite()
    {
        _currentSpriteIndex = (_currentSpriteIndex + 1) % _sprites.Length;
        _spriteRenderer.sprite = _sprites[_currentSpriteIndex];
        if (_currentSpriteIndex == 0)
        {
            _light.intensity = 2.5f;
        }
        if(_currentSpriteIndex == 1)
        {
            _light.intensity = 1.5f;
        }
        if(_currentSpriteIndex == 2)
        {
            _light.intensity = 0f;
        }
    }
}
