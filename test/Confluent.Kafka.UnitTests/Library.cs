// Copyright 2016-2017 Confluent Inc.
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
// http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.
//
// Refer to LICENSE for more information.

using Xunit;
using Confluent.Kafka.Impl;


namespace Confluent.Kafka.UnitTests
{
    public class LibraryTests
    {
        [Theory]
        [InlineData("ID=alpine", true)]
        [InlineData("ID=\"ALPINE\"", true)]
        [InlineData("ID=derived\nID_LIKE=\"alpine\"", true)]
        [InlineData("ID_LIKE='alpine'\nID=derived", true)]
        [InlineData("ID=derived\nID_LIKE=alpine", true)]
        [InlineData("ID=derived\nID_LIKE=\"linux ALPINE other\"", true)]
        [InlineData("ID=derived\nID_LIKE=\"  alpine  \"", true)]
        [InlineData("ID=debian\nID_LIKE=\"debian ubuntu\"", false)]
        [InlineData("ID=derived\nID_LIKE=\"not-alpine alpine-like\"", false)]
        [InlineData("ID=derived\nID_LIKE=\"\"", false)]
        [InlineData("ID=debian", false)]
        [InlineData("", false)]
        public void AlpineDetection(string osRelease, bool expected)
        {
            var distroInfo = PlatformApis.LoadDistroInfo(osRelease.Split('\n'));

            Assert.Equal(expected, distroInfo.IsAlpine);
        }

        [Fact]
        public void Version()
        {
            // test that an exception is not thrown.
            Assert.NotEqual(0, Library.Version);
        }

        [Fact]
        public void VersionString()
        {
            // test that an exception is not thrown.
            Assert.NotNull(Library.VersionString);
        }

        [Fact]
        public void DebugContexts()
        {
            // test that an exception is not thrown.
            Assert.NotEmpty(Library.DebugContexts);
        }
    }
}
