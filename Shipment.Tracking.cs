using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment09
{
    internal abstract partial class Shipment
    {
        private string trackingStatus = "In Transit";

        public string TrackingStatus
        {
            get { return trackingStatus; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    trackingStatus = value;
                }
            }
        }

        public string GetTrackingStatus()
        {
            if (TrackingStatus == "Delivered")
            {
                return $"Shipment {TrackingCode} has been Delivered.";
            }

            return $"Shipment {TrackingCode} is {TrackingStatus}.";
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            if (!string.IsNullOrWhiteSpace(newStatus))
            {
                TrackingStatus = newStatus;
                OnTrackingStatusChanged(newStatus);
            }
        }

        partial void OnTrackingStatusChanged(string newStatus);
    }
}