using UnityEngine;

namespace ZooWorld.Core.Movement
{
    public interface IMovement
    {
        Vector3 NextVelocity(BodyState body, float deltaTime);
    }
}
