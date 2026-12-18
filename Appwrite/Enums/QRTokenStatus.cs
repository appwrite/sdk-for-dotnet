using System;

namespace Appwrite.Enums
{
    public class QRTokenStatus : IEnum
    {
        public string Value { get; private set; }

        public QRTokenStatus(string value)
        {
            Value = value;
        }

        public static QRTokenStatus Approved => new QRTokenStatus("approved");
        public static QRTokenStatus Rejected => new QRTokenStatus("rejected");
    }
}
