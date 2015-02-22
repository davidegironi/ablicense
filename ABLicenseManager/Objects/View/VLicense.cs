#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;

namespace AB.License.Manager.Objects.View
{
    public class VLicense
    {
        public string Filename { get; set; }

        public string Product { get; set; }
        public string Owner { get; set; }
        public DateTime ExpirationDate { get; set; }
    }
}
