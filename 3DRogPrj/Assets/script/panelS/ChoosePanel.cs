using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ChoosePanel : basePanel 
{
    public roleSetting rs=new roleSetting();
    public int roleNum = 0;
    public int roleID=0;
    public Transform rolePoint;
    public Button back;
    public Button left;
    public Button right;
    public Button start;
    public TMP_Text name;
    public TMP_Text atk;
    public TMP_Text def;
    public TMP_Text hp;
    private GameObject _currentRoleModel;
    public override void Init()
    {
        roleNum = GameDataManager.Instance.rolesTable.roleSettings.Length;
        rolePoint = GameObject.Find("RolePoint").transform;
        loadRole();
        back.onClick.AddListener(async () =>
        {
            UIManager.Instance.hidePanel<ChoosePanel>();
            cameraC.Instance.isRewinding=true;
            if (_currentRoleModel != null)
            {
                Destroy(_currentRoleModel);
            }
            await Task.Delay(1000);
            UIManager.Instance.showPanel<BeginPanel>();
        });
        left.onClick.AddListener(() =>
        {
            // 先修改，再Clamp
            roleID--;
            roleID = Mathf.Clamp(roleID, 0, roleNum - 1);
            loadRole();
        });

        right.onClick.AddListener(() =>
        {
            roleID++;
            roleID = Mathf.Clamp(roleID, 0, roleNum - 1);
            loadRole();
        });

        start.onClick.AddListener(() =>

        {   
            
            roleManager.Instance.rs= rs;
        
            roleSetting selectRole = GameDataManager.Instance.rolesTable.roleSettings[roleID];
            StartCoroutine(StartGameCoroutine(roleID));
            UIManager.Instance.hidePanel<ChoosePanel>();
            
          
            
        });
    }
    public void loadRole()
    {
        if (_currentRoleModel != null)
        {
            Destroy(_currentRoleModel);
        }
         rs = GameDataManager.Instance.rolesTable.roleSettings[roleID];
       string path= rs.modelPath;
        GameObject prefab = Resources.Load<GameObject>(path);
        _currentRoleModel = GameObject.Instantiate(prefab, rolePoint.position, rolePoint.rotation, rolePoint);
        name.text=rs.name;
        atk.text=rs.atk.ToString("F2");
        def.text = rs.DEF.ToString("F2");
        hp.text = rs.HP.ToString("F2");
    }
    IEnumerator StartGameCoroutine(int selectId)
    {  
       
        AsyncOperation op = SceneManager.LoadSceneAsync("Dungeon");
        while (!op.isDone)
        {
            Debug.Log($"加载进度 {op.progress}");
            yield return null;
        }
        // ========= 场景加载完成之后，再执行生成角色 =========
        Debug.Log($"加载进度 {op.progress}");
        
      
    }

}
