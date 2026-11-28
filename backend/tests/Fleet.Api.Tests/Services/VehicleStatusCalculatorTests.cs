using Fleet.Api.Domain;
using Fleet.Api.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Fleet.Api.Tests.Services
{
    public class VehicleStatusCalculatorTests
    {
        private const string VehicleId = "VH-001";
        private const double BaseLatitude = 4.7110;
        private const double BaseLongitude = -74.0721;
        private const double AboutElevenMeters = 0.0001;
        private const double AboutFiveMeters = 0.00005;

        private static readonly DateTimeOffset Now = new(2025, 6, 1, 10, 0, 0, TimeSpan.Zero);

        private readonly VehicleStatusCalculator _calculator = new();

        [Fact]
        public void Calculate_ReturnsNoSignal_WhenLastReadingIsOlderThanTwoMinutes()
        {
            //Arrange
            var readings = new[] { ReadingAt(secondsAgo: 180) };

            //Act
            var status = _calculator.Calculate(readings, Now);
            //Assert
            Assert.Equal(VehicleStatus.NoSignal, status);
        }

        [Fact]
        public void Calculate_DoesNotReturnNoSignal_WhenLastReadingIsExactlyTwoMinutesOld()
        {
            var readings = new[] { ReadingAt(secondsAgo: 120) };

            var status = _calculator.Calculate(readings, Now);

            Assert.Equal(VehicleStatus.Stopped, status);
        }

        [Fact]
        public void Calculate_ReturnsMoving_WhenPositionChangedWithinLastMinute()
        {
            var readings = new[]
            {
            ReadingAt(secondsAgo: 20),
            ReadingAt(secondsAgo: 10, latitudeOffset: AboutElevenMeters)
        };

            var status = _calculator.Calculate(readings, Now);

            Assert.Equal(VehicleStatus.Moving, status);
        }

        [Fact]
        public void Calculate_ReturnsStopped_WhenPositionDidNotChangeForMoreThanOneMinute()
        {
            var readings = new[]
            {
            ReadingAt(secondsAgo: 90),
            ReadingAt(secondsAgo: 60),
            ReadingAt(secondsAgo: 30),
            ReadingAt(secondsAgo: 5)
        };

            var status = _calculator.Calculate(readings, Now);

            Assert.Equal(VehicleStatus.Stopped, status);
        }

        [Fact]
        public void Calculate_ReturnsStopped_WhenChangesAreOnlyGpsNoise()
        {
            var readings = new[]
            {
            ReadingAt(secondsAgo: 20),
            ReadingAt(secondsAgo: 10, latitudeOffset: AboutFiveMeters)
        };

            var status = _calculator.Calculate(readings, Now);

            Assert.Equal(VehicleStatus.Stopped, status);
        }

        [Fact]
        public void Calculate_ReturnsStopped_WhenLastReadingIsBetweenOneAndTwoMinutesOld()
        {
            var readings = new[]
            {
            ReadingAt(secondsAgo: 150),
            ReadingAt(secondsAgo: 90, latitudeOffset: AboutElevenMeters)
        };

            var status = _calculator.Calculate(readings, Now);

            Assert.Equal(VehicleStatus.Stopped, status);
        }

        [Fact]
        public void Calculate_ReturnsMoving_WhenPreviousReadingIsOutsideWindow()
        {
            var readings = new[]
            {
            ReadingAt(secondsAgo: 65),
            ReadingAt(secondsAgo: 55, latitudeOffset: AboutElevenMeters)
        };

            var status = _calculator.Calculate(readings, Now);

            Assert.Equal(VehicleStatus.Moving, status);
        }

        [Fact]
        public void Calculate_UsesMostRecentReading_WhenReadingsArriveOutOfOrder()
        {
            var readings = new[]
            {
            ReadingAt(secondsAgo: 5, latitudeOffset: AboutElevenMeters),
            ReadingAt(secondsAgo: 200)
        };

            var status = _calculator.Calculate(readings, Now);

            Assert.Equal(VehicleStatus.Moving, status);
        }

        [Fact]
        public void Calculate_Throws_WhenThereAreNoReadings()
        {
            Assert.Throws<ArgumentException>(() => _calculator.Calculate([], Now));
        }

        private static GpsReading ReadingAt(int secondsAgo, double latitudeOffset = 0) =>
            new(VehicleId, BaseLatitude + latitudeOffset, BaseLongitude, Now.AddSeconds(-secondsAgo));
    }
}
