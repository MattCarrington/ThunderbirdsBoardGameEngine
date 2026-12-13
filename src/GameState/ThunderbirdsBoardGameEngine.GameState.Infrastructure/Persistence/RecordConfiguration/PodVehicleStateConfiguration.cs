using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ThunderbirdsBoardGameEngine.GameState.Infrastructure.Persistence.Records;

namespace ThunderbirdsBoardGameEngine.GameState.Infrastructure.Persistence.RecordConfiguration
{
    internal sealed class PodVehicleStateConfiguration : IEntityTypeConfiguration<PodVehicleStateRecord>
    {
        public void Configure(EntityTypeBuilder<PodVehicleStateRecord> builder)
        {
            builder.ToTable("game_pod_vehicle_states");

            builder.HasKey(podVehicle => new
            {
                podVehicle.GameId,
                podVehicle.PodVehicleCode
            });

            builder.Property(podVehicle => podVehicle.PodVehicleCode)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(podVehicle => podVehicle.IsConstructed)
                .IsRequired();

            builder.Property(podVehicle => podVehicle.LocationCode)
                .HasMaxLength(100);
        }
    }
}
