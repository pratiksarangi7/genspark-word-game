using GameApplication.DAL;
using GameApplication.Engine;
using GameApplication.Models;

namespace GameApplication.Services
{
    public class GameService
    {
        public GameRecord? CreateGame(GameRecord gameRecord)
        {
            GameRepository gameRepository=new();
            var res=gameRepository.createGameRecord(gameRecord);
            return res;
        }
    }
}