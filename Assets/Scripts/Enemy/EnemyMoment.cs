using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class EnemyMoment : MonoBehaviour
{
    [SerializeField] protected EnemyData enemyData;

    [SerializeField] protected Transform[] wayPoints;
    protected int currentWayPointIndex = 0;
    protected float laneOffset;

    protected Animator animator;
    protected SpriteRenderer spriteRenderer;

    protected bool isTopped = false;

    private Vector2 finalOffset;   // offset cuối khi đến Castle
    private bool finalOffsetSet = false;

    protected virtual void Start()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (wayPoints == null || wayPoints.Length == 0)
        {
            GameObject container = GameObject.Find("Point");
            if (container != null)
            {
                int count = container.transform.childCount;
                wayPoints = new Transform[count];
                for (int i = 0; i < count; i++)
                {
                    wayPoints[i] = container.transform.GetChild(i);
                }
            }
        }
        // Mỗi enemy lệch trái/phải ngẫu nhiên 
        laneOffset = Random.Range(-0.3f, 0.3f);
    }
    protected virtual void Update()
    {
        if(!isTopped)
        {
            MoveByPoint();
        }
    }
    protected virtual void MoveByPoint()
    {
        if (currentWayPointIndex < wayPoints.Length)
        {
            // 1. Lấy target gốc
            Vector2 pointPos = wayPoints[currentWayPointIndex].position;

            // Nếu là waypoint cuối cùng (Castle)
            if (currentWayPointIndex == wayPoints.Length - 1)
            {
                if (!finalOffsetSet)
                {
                    finalOffset = Random.insideUnitCircle * 0.5f; // random 1 lần
                    finalOffsetSet = true;
                }
                pointPos += finalOffset; // dùng offset đã lưu
            }

            // 2. Tính pháp tuyến của đoạn đường hiện tại
            Vector2 nextPos = pointPos;
            if (currentWayPointIndex < wayPoints.Length - 1)
                nextPos = wayPoints[currentWayPointIndex + 1].position;

            Vector2 dirSegment = (nextPos - pointPos).normalized;
            Vector2 normal = new Vector2(-dirSegment.y, dirSegment.x);

            // 3. Tính target bị lệch (laneOffset random một lần khi Start)
            Vector2 target = pointPos + normal * laneOffset;

            Vector2 moveDir = (target - (Vector2)transform.position).normalized;

            // Xác định hướng
            // Mathf.Abs : Trả về giá trị tuyệt đối của một số
            if (Mathf.Abs(moveDir.x) > Mathf.Abs(moveDir.y))
            {
                // Đi ngang
                animator.SetFloat("Direction", 0);

                // Flip khi đi trái/phải
                if (moveDir.x < 0)
                    transform.localScale = new Vector3(-1, 1, 1);
                else
                    transform.localScale = new Vector3(1, 1, 1);
            }
            else if (moveDir.y > 0)
            {
                animator.SetFloat("Direction", 2); // Lên
            }
            else
            {
                animator.SetFloat("Direction", 1); // Xuống
            }

            transform.position = Vector2.MoveTowards(transform.position, target, enemyData.speed * Time.deltaTime);

            if (Vector2.Distance(transform.position, target) < 0.05f)
            {
                currentWayPointIndex++;
            }
        }
    }
    #region
    //[SerializeField] private EnemyData enemyData;

    //[Header("Waypoints (center line)")]
    //[SerializeField] private Transform[] wayPoints;

    //[Header("Lane settings")]
    //[SerializeField] private float laneWidth = 0.35f;     // biên nửa bề rộng làn
    //[SerializeField] private float cornerJitter = 0.05f;  // rung nhẹ mỗi corner
    ////[SerializeField] private bool snapToPathOnStart = true;

    //private Vector2[] offsetPath;     // path đã lệch làn
    //private float laneOffset;         // offset riêng của từng enemy
    //private int currentWayPointIndex = 0;

    //private Animator animator;
    //private SpriteRenderer spriteRenderer;

    //private void Start()
    //{
    //    animator = GetComponent<Animator>();
    //    spriteRenderer = GetComponent<SpriteRenderer>();

    //    // Lấy waypoint từ container nếu chưa kéo sẵn
    //    if (wayPoints == null || wayPoints.Length == 0)
    //    {
    //        GameObject container = GameObject.Find("Point");
    //        if (container != null)
    //        {
    //            int count = container.transform.childCount;
    //            wayPoints = new Transform[count];
    //            for (int i = 0; i < count; i++)
    //                wayPoints[i] = container.transform.GetChild(i);
    //        }
    //    }

    //    BuildOffsetPath(); // tạo đường đi lệch làn cho enemy này
    //}

    //private void Update()
    //{
    //    MoveByPoint();
    //}

    //// Tạo path song song (lệch trái/phải) dựa trên center line
    //private void BuildOffsetPath()
    //{
    //    if (wayPoints == null || wayPoints.Length == 0) return;

    //    laneOffset = Random.Range(-laneWidth, laneWidth); // mỗi enemy 1 offset cố định
    //    int n = wayPoints.Length;
    //    offsetPath = new Vector2[n];

    //    for (int i = 0; i < n; i++)
    //    {
    //        Vector2 p = wayPoints[i].position;
    //        Vector2 normal;

    //        if (i == 0)
    //        {
    //            // pháp tuyến theo đoạn đầu
    //            Vector2 dir = ((Vector2)wayPoints[1].position - p).normalized;
    //            normal = new Vector2(-dir.y, dir.x);
    //        }
    //        else if (i == n - 1)
    //        {
    //            // pháp tuyến theo đoạn cuối
    //            Vector2 dir = (p - (Vector2)wayPoints[i - 1].position).normalized;
    //            normal = new Vector2(-dir.y, dir.x);
    //        }
    //        else
    //        {
    //            // trung bình pháp tuyến 2 đoạn để bo góc mượt
    //            Vector2 dirPrev = (p - (Vector2)wayPoints[i - 1].position).normalized;
    //            Vector2 dirNext = ((Vector2)wayPoints[i + 1].position - p).normalized;
    //            Vector2 nPrev = new Vector2(-dirPrev.y, dirPrev.x);
    //            Vector2 nNext = new Vector2(-dirNext.y, dirNext.x);
    //            Vector2 avg = nPrev + nNext;
    //            normal = (avg.sqrMagnitude < 1e-6f) ? nNext : avg.normalized;
    //        }

    //        Vector2 jitter = (cornerJitter > 0f) ? Random.insideUnitCircle * cornerJitter : Vector2.zero;
    //        offsetPath[i] = p + normal * laneOffset + jitter;
    //    }
    //}

    //protected void MoveByPoint()
    //{
    //    if (offsetPath == null || currentWayPointIndex >= offsetPath.Length) return;

    //    Vector2 target = offsetPath[currentWayPointIndex];
    //    Vector2 moveDir = (target - (Vector2)transform.position).normalized;

    //    // định hướng animator + lật sprite
    //    if (Mathf.Abs(moveDir.x) > Mathf.Abs(moveDir.y))
    //    {
    //        animator.SetFloat("Direction", 0);
    //        transform.localScale = (moveDir.x < 0) ? new Vector3(-1, 1, 1) : new Vector3(1, 1, 1);
    //    }
    //    else if (moveDir.y > 0)
    //    {
    //        animator.SetFloat("Direction", 2); // lên
    //    }
    //    else
    //    {
    //        animator.SetFloat("Direction", 1); // xuống
    //    }

    //    transform.position = Vector2.MoveTowards(transform.position, target, enemyData.speed * Time.deltaTime);

    //    if (Vector2.Distance(transform.position, target) < 0.05f)
    //        currentWayPointIndex++;
    //}
    #endregion code di chuyển lệch làn kiểu mid-senior
}
