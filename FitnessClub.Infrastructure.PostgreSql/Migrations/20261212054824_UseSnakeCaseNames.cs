using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitnessClub.Infrastructure.PostgreSql.Migrations
{
    /// <inheritdoc />
    public partial class UseSnakeCaseNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Trainers_Specializations_SpecializationId",
                table: "Trainers");

            migrationBuilder.DropForeignKey(
                name: "FK_TrainingSessions_Clients_ClientId",
                table: "TrainingSessions");

            migrationBuilder.DropForeignKey(
                name: "FK_TrainingSessions_Gyms_GymId",
                table: "TrainingSessions");

            migrationBuilder.DropForeignKey(
                name: "FK_TrainingSessions_Trainers_TrainerId",
                table: "TrainingSessions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Trainers",
                table: "Trainers");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Trainers_PassportNumber",
                table: "Trainers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Specializations",
                table: "Specializations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Gyms",
                table: "Gyms");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Clients",
                table: "Clients");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Clients_PassportNumber",
                table: "Clients");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TrainingSessions",
                table: "TrainingSessions");

            migrationBuilder.RenameTable(
                name: "Trainers",
                newName: "trainers");

            migrationBuilder.RenameTable(
                name: "Specializations",
                newName: "specializations");

            migrationBuilder.RenameTable(
                name: "Gyms",
                newName: "gyms");

            migrationBuilder.RenameTable(
                name: "Clients",
                newName: "clients");

            migrationBuilder.RenameTable(
                name: "TrainingSessions",
                newName: "training_sessions");

            migrationBuilder.RenameColumn(
                name: "Gender",
                table: "trainers",
                newName: "gender");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "trainers",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "WorkExperience",
                table: "trainers",
                newName: "work_experience");

            migrationBuilder.RenameColumn(
                name: "SpecializationId",
                table: "trainers",
                newName: "specialization_id");

            migrationBuilder.RenameColumn(
                name: "PassportNumber",
                table: "trainers",
                newName: "passport_number");

            migrationBuilder.RenameColumn(
                name: "FullName",
                table: "trainers",
                newName: "full_name");

            migrationBuilder.RenameColumn(
                name: "BirthDate",
                table: "trainers",
                newName: "birth_date");

            migrationBuilder.RenameIndex(
                name: "IX_Trainers_SpecializationId",
                table: "trainers",
                newName: "ix_trainers_specialization_id");

            migrationBuilder.RenameIndex(
                name: "IX_Trainers_PassportNumber",
                table: "trainers",
                newName: "ix_trainers_passport_number");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "specializations",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "specializations",
                newName: "id");

            migrationBuilder.RenameIndex(
                name: "IX_Specializations_Name",
                table: "specializations",
                newName: "ix_specializations_name");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "gyms",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "gyms",
                newName: "id");

            migrationBuilder.RenameIndex(
                name: "IX_Gyms_Name",
                table: "gyms",
                newName: "ix_gyms_name");

            migrationBuilder.RenameColumn(
                name: "Gender",
                table: "clients",
                newName: "gender");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "clients",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "SubscriptionStartDate",
                table: "clients",
                newName: "subscription_start_date");

            migrationBuilder.RenameColumn(
                name: "SubscriptionEndDate",
                table: "clients",
                newName: "subscription_end_date");

            migrationBuilder.RenameColumn(
                name: "PhoneNumber",
                table: "clients",
                newName: "phone_number");

            migrationBuilder.RenameColumn(
                name: "PassportNumber",
                table: "clients",
                newName: "passport_number");

            migrationBuilder.RenameColumn(
                name: "FullName",
                table: "clients",
                newName: "full_name");

            migrationBuilder.RenameColumn(
                name: "BirthDate",
                table: "clients",
                newName: "birth_date");

            migrationBuilder.RenameIndex(
                name: "IX_Clients_SubscriptionEndDate",
                table: "clients",
                newName: "ix_clients_subscription_end_date");

            migrationBuilder.RenameIndex(
                name: "IX_Clients_PassportNumber",
                table: "clients",
                newName: "ix_clients_passport_number");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "training_sessions",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "TrainerId",
                table: "training_sessions",
                newName: "trainer_id");

            migrationBuilder.RenameColumn(
                name: "StartsAt",
                table: "training_sessions",
                newName: "starts_at");

            migrationBuilder.RenameColumn(
                name: "IsTrial",
                table: "training_sessions",
                newName: "is_trial");

            migrationBuilder.RenameColumn(
                name: "GymId",
                table: "training_sessions",
                newName: "gym_id");

            migrationBuilder.RenameColumn(
                name: "EndsAt",
                table: "training_sessions",
                newName: "ends_at");

            migrationBuilder.RenameColumn(
                name: "ClientId",
                table: "training_sessions",
                newName: "client_id");

            migrationBuilder.RenameIndex(
                name: "IX_TrainingSessions_TrainerId",
                table: "training_sessions",
                newName: "ix_training_sessions_trainer_id");

            migrationBuilder.RenameIndex(
                name: "IX_TrainingSessions_GymId_StartsAt",
                table: "training_sessions",
                newName: "ix_training_sessions_gym_id_starts_at");

            migrationBuilder.RenameIndex(
                name: "IX_TrainingSessions_ClientId",
                table: "training_sessions",
                newName: "ix_training_sessions_client_id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_trainers",
                table: "trainers",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_specializations",
                table: "specializations",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_gyms",
                table: "gyms",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_clients",
                table: "clients",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_training_sessions",
                table: "training_sessions",
                column: "id");

            migrationBuilder.AddCheckConstraint(
                name: "ck_trainers_passport_number",
                table: "trainers",
                sql: "length(passport_number) > 0 AND passport_number = btrim(passport_number)");

            migrationBuilder.AddCheckConstraint(
                name: "ck_clients_passport_number",
                table: "clients",
                sql: "length(passport_number) > 0 AND passport_number = btrim(passport_number)");

            migrationBuilder.AddForeignKey(
                name: "fk_trainers_specialization_specialization_id",
                table: "trainers",
                column: "specialization_id",
                principalTable: "specializations",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_training_sessions_clients_client_id",
                table: "training_sessions",
                column: "client_id",
                principalTable: "clients",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_training_sessions_gyms_gym_id",
                table: "training_sessions",
                column: "gym_id",
                principalTable: "gyms",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_training_sessions_trainers_trainer_id",
                table: "training_sessions",
                column: "trainer_id",
                principalTable: "trainers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_trainers_specialization_specialization_id",
                table: "trainers");

            migrationBuilder.DropForeignKey(
                name: "fk_training_sessions_clients_client_id",
                table: "training_sessions");

            migrationBuilder.DropForeignKey(
                name: "fk_training_sessions_gyms_gym_id",
                table: "training_sessions");

            migrationBuilder.DropForeignKey(
                name: "fk_training_sessions_trainers_trainer_id",
                table: "training_sessions");

            migrationBuilder.DropPrimaryKey(
                name: "pk_trainers",
                table: "trainers");

            migrationBuilder.DropCheckConstraint(
                name: "ck_trainers_passport_number",
                table: "trainers");

            migrationBuilder.DropPrimaryKey(
                name: "pk_specializations",
                table: "specializations");

            migrationBuilder.DropPrimaryKey(
                name: "pk_gyms",
                table: "gyms");

            migrationBuilder.DropPrimaryKey(
                name: "pk_clients",
                table: "clients");

            migrationBuilder.DropCheckConstraint(
                name: "ck_clients_passport_number",
                table: "clients");

            migrationBuilder.DropPrimaryKey(
                name: "pk_training_sessions",
                table: "training_sessions");

            migrationBuilder.RenameTable(
                name: "trainers",
                newName: "Trainers");

            migrationBuilder.RenameTable(
                name: "specializations",
                newName: "Specializations");

            migrationBuilder.RenameTable(
                name: "gyms",
                newName: "Gyms");

            migrationBuilder.RenameTable(
                name: "clients",
                newName: "Clients");

            migrationBuilder.RenameTable(
                name: "training_sessions",
                newName: "TrainingSessions");

            migrationBuilder.RenameColumn(
                name: "gender",
                table: "Trainers",
                newName: "Gender");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Trainers",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "work_experience",
                table: "Trainers",
                newName: "WorkExperience");

            migrationBuilder.RenameColumn(
                name: "specialization_id",
                table: "Trainers",
                newName: "SpecializationId");

            migrationBuilder.RenameColumn(
                name: "passport_number",
                table: "Trainers",
                newName: "PassportNumber");

            migrationBuilder.RenameColumn(
                name: "full_name",
                table: "Trainers",
                newName: "FullName");

            migrationBuilder.RenameColumn(
                name: "birth_date",
                table: "Trainers",
                newName: "BirthDate");

            migrationBuilder.RenameIndex(
                name: "ix_trainers_specialization_id",
                table: "Trainers",
                newName: "IX_Trainers_SpecializationId");

            migrationBuilder.RenameIndex(
                name: "ix_trainers_passport_number",
                table: "Trainers",
                newName: "IX_Trainers_PassportNumber");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "Specializations",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Specializations",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "ix_specializations_name",
                table: "Specializations",
                newName: "IX_Specializations_Name");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "Gyms",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Gyms",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "ix_gyms_name",
                table: "Gyms",
                newName: "IX_Gyms_Name");

            migrationBuilder.RenameColumn(
                name: "gender",
                table: "Clients",
                newName: "Gender");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Clients",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "subscription_start_date",
                table: "Clients",
                newName: "SubscriptionStartDate");

            migrationBuilder.RenameColumn(
                name: "subscription_end_date",
                table: "Clients",
                newName: "SubscriptionEndDate");

            migrationBuilder.RenameColumn(
                name: "phone_number",
                table: "Clients",
                newName: "PhoneNumber");

            migrationBuilder.RenameColumn(
                name: "passport_number",
                table: "Clients",
                newName: "PassportNumber");

            migrationBuilder.RenameColumn(
                name: "full_name",
                table: "Clients",
                newName: "FullName");

            migrationBuilder.RenameColumn(
                name: "birth_date",
                table: "Clients",
                newName: "BirthDate");

            migrationBuilder.RenameIndex(
                name: "ix_clients_subscription_end_date",
                table: "Clients",
                newName: "IX_Clients_SubscriptionEndDate");

            migrationBuilder.RenameIndex(
                name: "ix_clients_passport_number",
                table: "Clients",
                newName: "IX_Clients_PassportNumber");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "TrainingSessions",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "trainer_id",
                table: "TrainingSessions",
                newName: "TrainerId");

            migrationBuilder.RenameColumn(
                name: "starts_at",
                table: "TrainingSessions",
                newName: "StartsAt");

            migrationBuilder.RenameColumn(
                name: "is_trial",
                table: "TrainingSessions",
                newName: "IsTrial");

            migrationBuilder.RenameColumn(
                name: "gym_id",
                table: "TrainingSessions",
                newName: "GymId");

            migrationBuilder.RenameColumn(
                name: "ends_at",
                table: "TrainingSessions",
                newName: "EndsAt");

            migrationBuilder.RenameColumn(
                name: "client_id",
                table: "TrainingSessions",
                newName: "ClientId");

            migrationBuilder.RenameIndex(
                name: "ix_training_sessions_trainer_id",
                table: "TrainingSessions",
                newName: "IX_TrainingSessions_TrainerId");

            migrationBuilder.RenameIndex(
                name: "ix_training_sessions_gym_id_starts_at",
                table: "TrainingSessions",
                newName: "IX_TrainingSessions_GymId_StartsAt");

            migrationBuilder.RenameIndex(
                name: "ix_training_sessions_client_id",
                table: "TrainingSessions",
                newName: "IX_TrainingSessions_ClientId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Trainers",
                table: "Trainers",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Specializations",
                table: "Specializations",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Gyms",
                table: "Gyms",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Clients",
                table: "Clients",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TrainingSessions",
                table: "TrainingSessions",
                column: "Id");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Trainers_PassportNumber",
                table: "Trainers",
                sql: "length(\"PassportNumber\") > 0 AND \"PassportNumber\" = btrim(\"PassportNumber\")");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Clients_PassportNumber",
                table: "Clients",
                sql: "length(\"PassportNumber\") > 0 AND \"PassportNumber\" = btrim(\"PassportNumber\")");

            migrationBuilder.AddForeignKey(
                name: "FK_Trainers_Specializations_SpecializationId",
                table: "Trainers",
                column: "SpecializationId",
                principalTable: "Specializations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TrainingSessions_Clients_ClientId",
                table: "TrainingSessions",
                column: "ClientId",
                principalTable: "Clients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TrainingSessions_Gyms_GymId",
                table: "TrainingSessions",
                column: "GymId",
                principalTable: "Gyms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TrainingSessions_Trainers_TrainerId",
                table: "TrainingSessions",
                column: "TrainerId",
                principalTable: "Trainers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
