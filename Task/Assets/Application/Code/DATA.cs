using System;
using Cysharp.Threading.Tasks;
using UnityExtensions;

public class DATA : ReferenceBehaviour<DATA>
{
    public static event Action OnValueLoaded;

    public string API;
    public string LocalJSON;
    public Value Value;

    private void Start()
    {
        GetValue().Forget();
    }

    private async UniTask GetValue()
    {
        Response _ = await NetworkUtility.Request.Get.Data(API, timeout: 4);
        DebugLog.Assert(_.Success, _.JSON, _.JSON);

        if (!_.Success)
        {
            _.JSON = LocalJSON;
        }

        Value = _.Convert<Value>();
        OnValueLoaded?.Invoke();
    }
}
