using System;

namespace DelightAppartment.Core.Models
{
    public class ApartmentRequest
    {
        public Guid Id { get; set; }
        public DateTime RequestDate { get; set; }
        public string Status { get; set; }
        public string Details { get; set; }
    }
}