// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using TerraMap.Abstractions.Annotations;
using TerraMap.Rendering.Raster.Models.Services.Foundations.Surfaces.Exceptions;

namespace TerraMap.Rendering.Raster.Tests.Unit.Services.Foundations.Surfaces
{
    public partial class SurfaceServiceTests
    {
        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnAddOrModifyImageIfCancellationRequestedAsync()
        {
            // given
            MapImage someMapImage = CreateRandomMapImage();
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask addOrModifyImageTask =
                this.surfaceService.AddOrModifyImageAsync(someMapImage, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(addOrModifyImageTask.AsTask);
            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnAddOrModifyImageIfServiceErrorOccursAndLogItAsync(
            )
        {
            // given
            MapImage someMapImage = CreateRandomMapImage();
            var serviceException = new Exception(GetRandomString());

            this.surfaceBrokerMock.Setup(broker =>
                broker.DecodeImageAsync(someMapImage.Content))
                    .ThrowsAsync(serviceException);

            var failedSurfaceServiceException =
                new FailedSurfaceServiceException(
                    message: "Failed surface service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedSurfaceServiceException =
                new SurfaceServiceException(
                    message: "Surface service error occurred, contact support.",
                    innerException: failedSurfaceServiceException);

            // when
            ValueTask addOrModifyImageTask =
                this.surfaceService.AddOrModifyImageAsync(someMapImage, TestContext.Current.CancellationToken);

            SurfaceServiceException actualSurfaceServiceException =
                await Assert.ThrowsAsync<SurfaceServiceException>(
                    addOrModifyImageTask.AsTask);

            // then
            actualSurfaceServiceException.Should().BeEquivalentTo(
                expectedSurfaceServiceException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSurfaceServiceException))),
                        Times.Once);

            VerifyDecode(someMapImage.Content);

            VerifyNoOtherCalls();
        }
    }
}
