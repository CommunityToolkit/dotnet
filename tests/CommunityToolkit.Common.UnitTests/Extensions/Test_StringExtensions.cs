// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CommunityToolkit.Common.UnitTests.Extensions;

[TestClass]
public class Test_StringExtensions
{
    [TestMethod]
    [DataRow("test@myhost.com", true)]
    [DataRow("TEST@myhost.com", true)]
    [DataRow("Test.User+tag@myhost.com", true)]
    [DataRow("user@sub.myhost.com", true)]
    [DataRow("@myhost.com", false)]
    [DataRow("TEST@", false)]
    [DataRow("TEST@myhost", false)]
    [DataRow("TEST.@myhost.com", false)]
    [DataRow("TEST@myhost..com", false)]
    [DataRow("TEST@-myhost.com", false)]
    public void Test_StringExtensions_IsEmail(string value, bool expected)
    {
        Assert.AreEqual(expected, value.IsEmail());
    }
}
