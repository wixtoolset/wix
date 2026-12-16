// Copyright (c) .NET Foundation and contributors. All rights reserved. Licensed under the Microsoft Reciprocal License. See LICENSE.TXT file in the project root for full license information.

namespace WixToolsetTest.CoreIntegration
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Runtime.InteropServices;
    using WixInternal.Core.TestPackage;
    using WixInternal.TestSupport;
    using WixToolset.Data;
    using WixToolset.Data.Symbols;
    using Xunit;

    public class LongPathFixture
    {
        [Fact]
        public void TestLongPathSupport()
        {
            var testDataFolder = TestData.Get(@"TestData", "SingleFile");

            using (var fs = new DisposableFileSystem())
            {
                var folder = fs.GetFolder(create: true);

                // In a bit of a twist, WiX's long-path support relies on 8.3 short file names. As
                // [Raymond Chen suggests](https://devblogs.microsoft.com/oldnewthing/20181004-00/?p=99895),
                // not all file systems support 8.3 names. That includes ReFS, the file system used by 
                // Dev Drives. But even on NTFS, they can be disabled. So skip the test if the file system 
                // doesn't support 8.3 names. We determine that by checking that the test folder (already 
                // >8.3) is returned as-is from GetShortPathNameW (accounting for the terminating null),
                // instead of a shorter name.
                var shortLength = GetShortPathNameW(folder, null, 260);
                if (folder.Length <= shortLength)
                {
                    return;
                }

                while (folder.Length < 500)
                {
                    folder = Path.Combine(folder, new string('z', 100));
                }

                CopyDirectory(testDataFolder, folder);

                var baseFolder = fs.GetFolder();

                while (baseFolder.Length < 500)
                {
                    baseFolder = Path.Combine(baseFolder, new string('a', 100));
                }

                var intermediateFolder = Path.Combine(baseFolder, "obj");
                var outputPath = Path.Combine(baseFolder, "bin", "test.msi");

                var result = WixRunner.Execute(
                [
                    "build",
                    Path.Combine(folder, "Package.wxs"),
                    Path.Combine(folder, "PackageComponents.wxs"),
                    "-loc", Path.Combine(folder, "Package.en-us.wxl"),
                    "-bindpath", Path.Combine(folder, "data"),
                    "-intermediateFolder", intermediateFolder,
                    "-o", outputPath,
                ]);

                result.AssertSuccess();

                Assert.True(File.Exists(Path.Combine(baseFolder, "bin", "test.msi")));
                Assert.True(File.Exists(Path.Combine(baseFolder, "bin", "test.wixpdb")));
                Assert.True(File.Exists(Path.Combine(baseFolder, "bin", "PFiles", "Example Corporation MsiPackage", "test.txt")));

                var intermediate = Intermediate.Load(Path.Combine(baseFolder, "bin", "test.wixpdb"));

                var section = intermediate.Sections.Single();

                var fileSymbol = section.Symbols.OfType<FileSymbol>().First();
                WixAssert.StringEqual(Path.Combine(folder, @"data\test.txt"), fileSymbol[FileSymbolFields.Source].AsPath().Path);
                WixAssert.StringEqual(@"test.txt", fileSymbol[FileSymbolFields.Source].PreviousValue.AsPath().Path);
            }
        }

        private static void CopyDirectory(string sourceFolder, string targetFolder)
        {
            // Ensure the target directory exists
            Directory.CreateDirectory(targetFolder);

            // Copy all files
            foreach (var file in Directory.GetFiles(sourceFolder))
            {
                var targetFile = Path.Combine(targetFolder, Path.GetFileName(file));

                File.Copy(file, targetFile);
            }

            // Recursively copy subdirectories
            foreach (var subFolder in Directory.GetDirectories(sourceFolder))
            {
                var targetSubFolder = Path.Combine(targetFolder, Path.GetFileName(subFolder));

                CopyDirectory(subFolder, targetSubFolder);
            }
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern uint GetShortPathNameW(string lpszLongPath, char[] lpszShortPath, int cchBuffer);
    }
}
