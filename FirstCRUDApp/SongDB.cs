using Microsoft.Data.SqlClient;

namespace FirstCRUDApp;

public static class SongDB
{
    public static List<Song> GetAllSongs()
    {
        using SqlConnection con = GetConnection();

        // Prepare our SQL
        using SqlCommand selectCommand = new()
        {
            Connection = con,
            CommandText =
                """
                SELECT Id
                , Genre
                , Artists
                , SongTitle
                , Album
                , NumberOfStreams
                , SongFileLocation 
                FROM Songs
                """
        };

        // Open the connection to the database
        con.Open();

        // Execute SQL
        using SqlDataReader reader = selectCommand.ExecuteReader();

        // Read results and put data into a List<Song>
        List<Song> songs = [];

        while (reader.Read())
        {
            Song mySong = new()
            {
                Id = Convert.ToInt32(reader["Id"]),
                // Conditional/ternary operator to check if Genre is null in the database
                Genre = reader["Genre"] == DBNull.Value ? null : reader["Genre"].ToString(),
                Artists = [reader["Artists"].ToString() ?? string.Empty],
                // Set song title to value but if it's null use empty string instead. This is a null coalescing operator
                SongTitle = reader["SongTitle"].ToString() ?? string.Empty,
                Album = reader["Album"].ToString() ?? string.Empty,
                NumberOfStreams = Convert.ToUInt64(reader["NumberOfStreams"]),
                SongFileLocation = reader["SongFileLocation"].ToString() ?? string.Empty
            };

            songs.Add(mySong);
        }

        // Close the connection to the database
        //con.Close(); // Not needed because of the using statement

        // Return the list of songs
        return songs;
    }

    public static void AddSong(Song song)
    {
        throw new NotImplementedException();
    }

    public static void UpdateSong(Song song)
    {
        using SqlConnection con = GetConnection();
        using SqlCommand updateCommand = new()
        {
            Connection = con,
            CommandText =
                """
                UPDATE Songs
                SET Genre = @Genre,
                    Artists = @Artists,
                    SongTitle = @SongTitle,
                    Album = @Album,
                    NumberOfStreams = @NumberOfStreams,
                    SongFileLocation = @SongFileLocation
                WHERE Id = @Id
                """
        };

        updateCommand.Parameters.Add("@Genre", System.Data.SqlDbType.NVarChar, 100).Value =
            song.Genre is null ? DBNull.Value : song.Genre;
        updateCommand.Parameters.Add("@Artists", System.Data.SqlDbType.NVarChar, 500).Value =
            string.Join(", ", song.Artists);
        updateCommand.Parameters.Add("@SongTitle", System.Data.SqlDbType.NVarChar, 374).Value = song.SongTitle;
        updateCommand.Parameters.Add("@Album", System.Data.SqlDbType.NVarChar, 200).Value = song.Album;
        updateCommand.Parameters.Add("@NumberOfStreams", System.Data.SqlDbType.Decimal).Value =
            Convert.ToDecimal(song.NumberOfStreams);
        updateCommand.Parameters["@NumberOfStreams"].Precision = 20;
        updateCommand.Parameters["@NumberOfStreams"].Scale = 0;
        updateCommand.Parameters.Add("@SongFileLocation", System.Data.SqlDbType.NVarChar, 260).Value =
            song.SongFileLocation;
        updateCommand.Parameters.Add("@Id", System.Data.SqlDbType.Int).Value = song.Id;

        con.Open();
        updateCommand.ExecuteNonQuery();
    }

    public static void DeleteSong(int songId)
    {
        // Connection is disposed of automatically when the using block ends
        using SqlConnection con = GetConnection();

        using SqlCommand deleteCommand = new("DELETE FROM Songs WHERE Id = @SongId", con);
        deleteCommand.Parameters.AddWithValue("@SongId", songId);

        con.Open();
        deleteCommand.ExecuteNonQuery();
    }

    private static SqlConnection GetConnection()
    {
        // Data Source = server name or IP address
        // Initial Catalog = database name
        // Integrated Security = true means use Windows Authentication
        // Trust Server Certificate = true means trust the server's SSL certificate
        return new("Data Source=localhost;Initial Catalog=SongDb;Integrated Security=True;Trust Server Certificate=True;");
    }
}
