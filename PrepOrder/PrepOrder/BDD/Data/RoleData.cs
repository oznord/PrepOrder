using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using PrepOrder.BDD;
using PrepOrder.Models;

namespace PrepOrder.BDD.Data
{
    internal class RoleData
    {
        public async Task<List<Role>> GetAllRolesAsync(
            CancellationToken cancellationToken = default)
        {
            List<Role> elements = new List<Role>();

            await using SqlConnection connection =
                await Connexion.OpenConnectionAsync(cancellationToken);

            await using SqlCommand command =
                new SqlCommand("PRC_GET_ROLE", connection);

            command.CommandType = CommandType.StoredProcedure;

            await using SqlDataReader reader =
                await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                Role element = new Role(
                    Convert.ToInt32(reader["idRole"]),
                    Convert.ToString(reader["libelleRole"]) ?? string.Empty
                );

                elements.Add(element);
            }

            return elements;
        }


        public async Task<Role?> GetRoleByUserIdAsync(
            int idUser,
            CancellationToken cancellationToken = default)
        {
            await using SqlConnection connection =
                await Connexion.OpenConnectionAsync(cancellationToken);
            await using SqlCommand command =
                new SqlCommand("PRC_GET_ROLEBYUSER", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@idUser", SqlDbType.Int).Value = idUser;
            await using SqlDataReader reader =
                await command.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
            {
                return null;
            }
            Role role = new Role(
                Convert.ToInt32(reader["idRole"]),
                Convert.ToString(reader["libelleRole"]) ?? string.Empty
            );
            return role;
        }
    }
}
