import asyncio
import json

import websockets

SERVER = "ws://127.0.0.1:8080/ws"


async def receive_type(socket, expected_type, timeout=5):
    async def receive():
        while True:
            message = json.loads(await socket.recv())
            if message.get("type") == expected_type:
                return message

    return await asyncio.wait_for(receive(), timeout=timeout)


async def main():
    async with websockets.connect(SERVER) as first:
        first_joined = await receive_type(first, "joined")
        first_id = first_joined["player"]["id"]
        first_world = await receive_type(first, "world_state")
        assert len(first_world["players"]) == 1
        assert first_world["players"][0]["id"] == first_id

        async with websockets.connect(SERVER) as second:
            second_joined = await receive_type(second, "joined")
            second_id = second_joined["player"]["id"]
            second_world = await receive_type(second, "world_state")
            world_ids = {player["id"] for player in second_world["players"]}
            assert world_ids == {first_id, second_id}

            # Existing clients must learn about a newly joined player.
            joined_update = await receive_type(first, "player_moved")
            assert joined_update["player"]["id"] == second_id

            await first.send(json.dumps({"type": "move", "x": 3.0, "y": 2.0}))
            first_move = await receive_type(first, "player_moved")
            second_move = await receive_type(second, "player_moved")
            assert first_move["player"]["id"] == first_id
            assert second_move["player"]["x"] == 3.0
            assert second_move["player"]["y"] == 2.0

            await first.send(json.dumps({"type": "chat", "text": "Teste multiplayer OK"}))
            first_chat = await receive_type(first, "chat")
            second_chat = await receive_type(second, "chat")
            assert first_chat["message"] == "Teste multiplayer OK"
            assert second_chat["player"]["id"] == first_id

        # A disconnected player must be removed from the remaining clients.
        left = await receive_type(first, "player_left")
        assert left["player"]["id"] == second_id

    print("PASS: two players, world snapshot, movement, global chat and disconnect.")


if __name__ == "__main__":
    asyncio.run(main())
