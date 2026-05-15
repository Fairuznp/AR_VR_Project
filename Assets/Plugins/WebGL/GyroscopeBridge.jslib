mergeInto(LibraryManager.library, {

    /**
     * Request DeviceOrientation permission (required on iOS 13+).
     * Dipanggil dari C# VRCameraController.
     */
    RequestGyroPermission: function() {
        if (typeof DeviceOrientationEvent !== 'undefined' &&
            typeof DeviceOrientationEvent.requestPermission === 'function') {
            // iOS 13+ requires user gesture to request permission
            // Create a temporary button overlay
            var overlay = document.createElement('div');
            overlay.id = 'gyro-permission-overlay';
            overlay.style.cssText = 'position:fixed;top:0;left:0;width:100%;height:100%;' +
                'background:rgba(0,0,0,0.85);display:flex;justify-content:center;' +
                'align-items:center;z-index:99999;flex-direction:column;';

            var text = document.createElement('p');
            text.textContent = 'Tap to enable VR gyroscope';
            text.style.cssText = 'color:white;font-size:20px;font-family:Arial,sans-serif;' +
                'margin-bottom:20px;text-align:center;';

            var btn = document.createElement('button');
            btn.textContent = 'Enable Gyroscope';
            btn.style.cssText = 'padding:16px 40px;font-size:18px;border:none;' +
                'border-radius:12px;background:linear-gradient(135deg,#667eea,#764ba2);' +
                'color:white;cursor:pointer;font-family:Arial,sans-serif;' +
                'box-shadow:0 4px 15px rgba(102,126,234,0.4);';

            btn.addEventListener('click', function() {
                DeviceOrientationEvent.requestPermission()
                    .then(function(response) {
                        if (response === 'granted') {
                            console.log('[GyroscopeBridge] Gyroscope permission granted!');
                        } else {
                            console.warn('[GyroscopeBridge] Gyroscope permission denied.');
                        }
                        overlay.remove();
                    })
                    .catch(function(error) {
                        console.error('[GyroscopeBridge] Permission error:', error);
                        overlay.remove();
                    });
            });

            overlay.appendChild(text);
            overlay.appendChild(btn);
            document.body.appendChild(overlay);
        } else {
            console.log('[GyroscopeBridge] DeviceOrientation permission not required on this device.');
        }
    },

    /**
     * Check if gyroscope is available
     */
    IsGyroAvailable: function() {
        return (window.DeviceOrientationEvent !== undefined) ? 1 : 0;
    }
});
