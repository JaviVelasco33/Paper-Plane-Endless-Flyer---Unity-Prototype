using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TileSmoothAppearance : MonoBehaviour
{
    private Vector3 _targetScale;
    private float _appearanceTimer = 0f;
    private float _appearanceDuration = 0.6f;

    // Start is called before the first frame update
    void Start()
    {
        _targetScale = transform.localScale;

        // Starting scale is flat on the Y axis, so it appears to grow upwards
        transform.localScale = new Vector3(_targetScale.x, 0f, _targetScale.z);
    }

    // Update is called once per frame
    void Update()
    {
        if (_appearanceTimer < _appearanceDuration)
        {
            _appearanceTimer += Time.deltaTime;
            float progress = _appearanceTimer / _appearanceDuration;

            // Interpolate the Y scale from 0 to target using a smooth curve for a more natural emergence
            float smoothProgress = Mathf.SmoothStep(0f, 1f, progress);

            transform.localScale = new Vector3(_targetScale.x, _targetScale.y * smoothProgress, _targetScale.z);
        }
        else
        {
            transform.localScale = _targetScale;
            // Destroy the script component, not the GameObject, so the tile remains but the script stops running
            Destroy(this); 
        }
    }
}
