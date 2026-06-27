using UnityEngine;

public class MarkerTrigger : MonoBehaviour {
    public int markerID; // 0, 1, 2... dst

    // Pasang di DefaultObserverEventHandler -> OnTargetFound
    public void OnMarkerFound() {
        if (ARGiziManager.instance != null) {
            // Beri tahu Manager untuk mengingat ID ini dan memunculkan tombol
            ARGiziManager.instance.SetMarkerAktif(markerID); 
        }
    }

    // Pasang di DefaultObserverEventHandler -> OnTargetLost
    public void OnMarkerLost() {
        if (ARGiziManager.instance != null) {
            // Beri tahu Manager untuk mereset ingatan dan menyembunyikan tombol
            ARGiziManager.instance.HapusMarkerAktif(); 
        }
    }
}