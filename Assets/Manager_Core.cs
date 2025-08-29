using UnityEngine;

public class Manager_Core : MonoBehaviour
{
    public SCRPlayer P1, P2;
    public float stageWidth, fighterWidth, screenWidth;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //Update player positions
        CheckRelativeWallPosition(P1, P2);

        //Check if fighters are close to wall - if yes, assign wall state
        //CheckWall(P1); CheckWall(P2);

        //After checking walls, set L / R position relative to each other
        //SetRelativePositionFlags(P1, P2);

        //Now, check if fighters need to be moved apart
        CheckProximity(P1, P2);
    }

    private void CheckRelativeWallPosition(SCRPlayer P1, SCRPlayer P2)
    {
        SCRPlayer L = P1; SCRPlayer R = P2;
        if (P2.positionOnStage < PositionCode.RIGHT)
        {
            L = P2; R = P1;
        }
        float stageRange = (stageWidth / 2.0f) - (fighterWidth / 2.0f) - 0.2f;

        //If one fighter still qualifies for wall state, it keeps it
        if(L.positionOnStage == PositionCode.LEFTWALL && L.transform.position.x < -stageRange)
            R.positionOnStage = PositionCode.RIGHT;
        else if (R.positionOnStage == PositionCode.RIGHTWALL && R.transform.position.x > stageRange)
            L.positionOnStage = PositionCode.LEFT;

        //Otherwise, reassign L / R status, then check if either is close enough to the wall
        else
        {
            if (P1.transform.position.x < P2.transform.position.x)
            {
                P1.positionOnStage = PositionCode.LEFT; P2.positionOnStage = PositionCode.RIGHT;
                P1 = L; P2 = R;
            }
            else if (P2.transform.position.x < P1.transform.position.x)
            {
                P2.positionOnStage = PositionCode.LEFT; P1.positionOnStage = PositionCode.RIGHT;
                P2 = L; P1 = R;
            }

            if (L.transform.position.x < -stageRange) L.positionOnStage = PositionCode.LEFTWALL;
            if (R.transform.position.x > stageRange) R.positionOnStage = PositionCode.RIGHTWALL;
        }
    }

    private void CheckWall(SCRPlayer P)
    {
        float stageRange = (stageWidth / 2.0f) - (fighterWidth / 2.0f) - 0.2f;
        if(P.positionOnStage < PositionCode.RIGHT)
        {
            P.positionOnStage = (P.transform.position.x < -stageRange ? PositionCode.LEFTWALL : PositionCode.LEFT);
        }
        else
        {
            P.positionOnStage = (P.transform.position.x > stageRange ? PositionCode.RIGHTWALL : PositionCode.RIGHT);
        }
    }

    private void SetRelativePositionFlags(SCRPlayer P1, SCRPlayer P2)
    {
        if(P1.positionOnStage == PositionCode.LEFTWALL || P1.positionOnStage == PositionCode.RIGHTWALL)
        {
            P2.positionOnStage = (P1.positionOnStage == PositionCode.LEFTWALL ? PositionCode.RIGHT : PositionCode.LEFT);
        }
        else if(P2.positionOnStage == PositionCode.LEFTWALL || P2.positionOnStage == PositionCode.RIGHTWALL)
        {
            P1.positionOnStage = (P2.positionOnStage == PositionCode.LEFTWALL ? PositionCode.RIGHT : PositionCode.LEFT);
        }
        else 
        {
            if(P1.transform.position.x < P2.transform.position.x)
            {
                P1.positionOnStage = PositionCode.LEFT; P2.positionOnStage = PositionCode.RIGHT;
            }
            else if (P2.transform.position.x < P1.transform.position.x)
            {
                P2.positionOnStage = PositionCode.LEFT; P1.positionOnStage = PositionCode.RIGHT;
            }
        }
    }

    private void CheckProximity(SCRPlayer P1, SCRPlayer P2)
    {
        if (Mathf.Abs(P1.transform.position.x - P2.transform.position.x) < fighterWidth && P1.dashCount == 0 && P2.dashCount == 0)
        {
            SCRPlayer L = P1; SCRPlayer R = P2;
            if (P2.positionOnStage < PositionCode.RIGHT)
            {
                L = P2; R = P1;
            }

            //get distances from closest wall
            float LDist = Mathf.Abs(L.transform.position.x - (-stageWidth / 2.0f));
            LDist -= fighterWidth / 2.0f;
            float RDist = Mathf.Abs(R.transform.position.x - (stageWidth / 2.0f));
            RDist -= fighterWidth / 2.0f;
            float FDist = R.transform.position.x - L.transform.position.x;
            float DistToMove = fighterWidth - FDist;

            //if too close to left wall, adjust
            if(LDist < fighterWidth / 2.0f)
            {
                float X = DistToMove - LDist;
                //Move L left half of FDist
                L.transform.position -= new Vector3((DistToMove / 2.0f) - X, 0, 0);

                //Move R right half of FDist
                R.transform.position += new Vector3((DistToMove / 2.0f) + X, 0, 0);
            }
            else if (RDist < fighterWidth / 2.0f)
            {
                float X = DistToMove - RDist;
                //Move L left half of FDist
                L.transform.position -= new Vector3((DistToMove / 2.0f) + X, 0, 0);

                //Move R right half of FDist
                R.transform.position += new Vector3((DistToMove / 2.0f) - X, 0, 0);
            }
            else
            {
                //Move L left half of FDist
                L.transform.position -= new Vector3(DistToMove / 2.0f, 0, 0);

                //Move R right half of FDist
                R.transform.position += new Vector3(DistToMove / 2.0f, 0, 0);
            }
        }
    }
}
