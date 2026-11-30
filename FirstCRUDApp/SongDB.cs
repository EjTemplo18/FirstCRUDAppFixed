using Microsoft.Data.SqlClient;

namespace FirstCRUDApp;

public static class SongDB
{
    private static SqlConnection GetConnection()
    {
        SqlConnection con = new()
        {
            ConnectionString = "Data Source=localhost;Initial Catalog=SongDb;Integrated Security=True;Trust Server Certificate=True;"
        };

        con.Open();
        return con;
    }

    public static List<Song> GetAllSongs()
    {
        // Get connection to database
        SqlConnection con = GetConnection();

        // Prepare our SQL
        SqlCommand selectCommand = new();
        selectCommand.Connection = con;
        selectCommand.CommandText =
            """
            SELECT Id
            , Genre
            , Artists
            , SongTitle
            , Album
            , NumberOfStreams
            , SongFileLocation 
            FROM Songs
            """;

        // Execute SQL
        SqlDataReader reader = selectCommand.ExecuteReader();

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
        //con.Close(); /// Not needed because of the using statement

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
            CommandText = """
                UPDATE Songs
                SET Genre = @Genre
                , Artists = @Artists
                , SongTitle = @SongTitle
                , Album = @Album
                , NumberOfStreams = @NumberOfStreams
                , SongFileLocation = @SongFileLocation
                WHERE Id = @SongId
                """
        };

        updateCommand.Parameters.AddWithValue("@SongId", song.Id);
        updateCommand.Parameters.AddWithValue("@Genre", (object?)song.Genre ?? DBNull.Value);
        updateCommand.Parameters.AddWithValue("@Artists", string.Join(", ", song.Artists));
        updateCommand.Parameters.AddWithValue("@SongTitle", song.SongTitle);
        updateCommand.Parameters.AddWithValue("@Album", song.Album);
        updateCommand.Parameters.AddWithValue("@NumberOfStreams", checked((long)song.NumberOfStreams));
        updateCommand.Parameters.AddWithValue("@SongFileLocation", song.SongFileLocation);

        updateCommand.ExecuteNonQuery();
    }

    public static void DeleteSong(int songId)
    {
        // Connection is disposed of automatically when the using block ends
        using SqlConnection con = GetConnection();

        using SqlCommand deleteCommand = new()
        {
            Connection = con,
            CommandText = "DELETE FROM Songs WHERE Id = @SongId"
        };

        deleteCommand.Parameters.AddWithValue("@SongId", songId);
        deleteCommand.ExecuteNonQuery();
    }
}
