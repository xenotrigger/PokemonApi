PokeApi Console Application

Description:
C# console application that retrieves data from the PokeAPI 
using the Httpclient, async and await.  This program iterates
over the data returned from the API and displays a list of
Pokémon names in the console window.

How it works:
Make a asynchronous http request to the PokeAPI
Waits for the response without blocking the program
Deserializes the json response into C# object
Iterates it over the Pokémon data
and then displays the Pokémon names in the console