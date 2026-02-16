using System;
using Microsoft.Data.SqlClient;

class TestConnection
{
    static void Main()
    {
        // Essayer plusieurs configurations de connexion
        string[] connectionStrings = new string[]
        {
            "Server=192.168.2.118;Database=MS_DECLARATION;User ID=Admin_Yves;Password=$Yvann@Uriel2022#;Connect Timeout=30;Encrypt=False;Trust Server Certificate=True;",
            "Server=192.168.2.118;Database=MS_DECLARATION;User ID=Admin_Yves;Password=$Yvann@Uriel2022#;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;",
            "Data Source=192.168.2.118;Database=MS_DECLARATION;User ID=Admin_Yves;Password=$Yvann@Uriel2022#;Connect Timeout=30;Encrypt=False;Trust Server Certificate=True;",
            "Server=192.168.2.118;Database=MS_DECLARATION;User ID=Admin_Yves;Password=$Yvann@Uriel2022#;Connect Timeout=30;Integrated Security=False;Encrypt=False;",
            "Server=192.168.2.118,1433;Database=MS_DECLARATION;User ID=Admin_Yves;Password=$Yvann@Uriel2022#;Connect Timeout=30;Encrypt=False;Trust Server Certificate=True;"
        };
        
        Console.WriteLine("Test de connexion à la base de données...");
        Console.WriteLine($"Serveur: 192.168.2.118");
        Console.WriteLine($"Base de données: MS_DECLARATION");
        Console.WriteLine($"Utilisateur: Admin_Yves");
        Console.WriteLine();
        
        bool connected = false;
        string workingConnectionString = "";
        
        for (int i = 0; i < connectionStrings.Length; i++)
        {
            Console.WriteLine($"[Tentative {i + 1}/{connectionStrings.Length}]");
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionStrings[i]))
                {
                    Console.WriteLine("  Connexion en cours...");
                    connection.Open();
                    Console.WriteLine("  ✓ CONNEXION RÉUSSIE!");
                    Console.WriteLine($"  Version SQL Server: {connection.ServerVersion}");
                    Console.WriteLine($"  État: {connection.State}");
                    
                    // Test de requête simple
                    using (SqlCommand command = new SqlCommand("SELECT DB_NAME() as DatabaseName", connection))
                    {
                        var dbName = command.ExecuteScalar();
                        Console.WriteLine($"  Base de données active: {dbName}");
                    }
                    
                    workingConnectionString = connectionStrings[i];
                    connected = true;
                    
                    // Vérifier les tables existantes
                    Console.WriteLine("\n  Tables dans la base de données:");
                    using (SqlCommand command = new SqlCommand("SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE'", connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            int count = 0;
                            while (reader.Read())
                            {
                                Console.WriteLine($"    - {reader["TABLE_NAME"]}");
                                count++;
                            }
                            Console.WriteLine($"\n  Total: {count} table(s) trouvée(s)");
                        }
                    }
                    break;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"  ✗ Échec (Erreur SQL {ex.Number}): {ex.Message.Substring(0, Math.Min(100, ex.Message.Length))}...");
                if (ex.Number == 18456)
                {
                    Console.WriteLine("     ⚠ Erreur d'authentification");
                }
                else if (ex.Number == 4060)
                {
                    Console.WriteLine("     ⚠ Base de données inaccessible");
                }
                else if (ex.Number == 233)
                {
                    Console.WriteLine("     ⚠ Problème de protocole réseau");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  ✗ Échec: {ex.Message.Substring(0, Math.Min(100, ex.Message.Length))}...");
            }
            Console.WriteLine();
        }
        
        if (connected)
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("CHAÎNE DE CONNEXION QUI FONCTIONNE:");
            Console.WriteLine(workingConnectionString);
            Console.WriteLine("========================================");
        }
        else
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("❌ AUCUNE CONNEXION RÉUSSIE");
            Console.WriteLine("Vérifiez que:");
            Console.WriteLine("  1. Le serveur SQL Server 'DSI-P1' est démarré");
            Console.WriteLine("  2. Le serveur accepte les connexions TCP/IP");
            Console.WriteLine("  3. L'utilisateur 'msuser' existe avec le bon mot de passe");
            Console.WriteLine("  4. La base de données 'MS_DECLARATION' existe");
            Console.WriteLine("  5. Aucun pare-feu ne bloque la connexion");
            Console.WriteLine("========================================");
        }
        
        Console.WriteLine("\nTest terminé.");
    }
}
