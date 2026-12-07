using Tekla.Structures.Model;

namespace TeklaAppExtension;

public class TeklaService : ITeklaService
{
    public string GetModelName()
    {
        var model = ConnectedModel();
        return model.GetInfo().ModelName;
    }

    public int DeleteSelectedObjects()
    {
        var model = ConnectedModel();
        var selector = new Tekla.Structures.Model.UI.ModelObjectSelector();
        var selectedObjects = selector.GetSelectedObjects();

        int objectCount = 0;
        while (selectedObjects.MoveNext())
        {
            if (selectedObjects.Current != null)
            {
                bool success = selectedObjects.Current.Delete();
                if (success)
                {
                    objectCount++;
                }
            }
        }

        model.CommitChanges();
        return objectCount;
    }

    public int SetCommentOnSelectedObjects(string comment, CancellationToken cancellationToken)
    {
        var model = ConnectedModel();
        var selector = new Tekla.Structures.Model.UI.ModelObjectSelector();
        var selectedObjects = selector.GetSelectedObjects();

        int objectCount = 0;
        while (selectedObjects.MoveNext())
        {
            if (selectedObjects.Current != null)
            {
                cancellationToken.ThrowIfCancellationRequested();
                bool success = selectedObjects.Current.SetUserProperty("comment", comment);
                if (success)
                {
                    selectedObjects.Current.Modify();
                    objectCount++;
                }
            }
        }

        model.CommitChanges();
        return objectCount;
    }

    private static Model ConnectedModel()
    {
        var model = new Model();
        if (!model.GetConnectionStatus())
            throw new InvalidOperationException("Tekla Structures is not running or no model is open.");
        return model;
    }
}

public interface ITeklaService
{
    string GetModelName();

    int DeleteSelectedObjects();

    int SetCommentOnSelectedObjects(string comment, CancellationToken cancellationToken);
}
