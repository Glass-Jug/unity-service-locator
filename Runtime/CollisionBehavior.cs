namespace GlassJug.ServiceLocator
{
    /// <summary>
    /// <para>
    /// The behavior when a collision occurs in <see cref="ServiceLocator.RegisterService"/>:
    /// </para>
    /// <para>
    /// <see cref="Ignore"/>: Doesn't replace previously registered service and returns quietly.
    /// </para>
    /// <para>
    /// <see cref="Replace"/>: Replaces previously registered service and returns quietly.
    /// </para>
    /// <para>
    /// <see cref="Exception"/>: Throws an exception.
    /// </para>
    /// <seealso cref="ServiceLocator"/>
    /// </summary>
    public enum CollisionBehavior
    {
        Ignore,
        Replace,
        Exception
    }
}