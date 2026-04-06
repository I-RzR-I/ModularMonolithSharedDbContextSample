// ***********************************************************************
//  Assembly         : MMDbConnect.MMCore
//  Author           : RzR
//  Created On       : 2026-03-30 14:03
// 
//  Last Modified By : RzR
//  Last Modified On : 2026-04-06 15:31
// ***********************************************************************
//  <copyright file="MMCoreInfo.cs" company="RzR SOFT & TECH">
//   Copyright © RzR. All rights reserved.
//  </copyright>
// 
//  <summary>
//  </summary>
// ***********************************************************************

namespace MMDbConnect.Core
{
    public static class MMCoreInfo
    {
        public const string DefaultDbConnection =
            "Host=localhost;Port=5432;Username=postgres;Password=admin;Persist Security Info=true;Database=MMDbContextV2;MaxPoolSize=1000;";
    }
}