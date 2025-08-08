// plugins required
// - Pipeline: AWS Steps
@Library("shared-library") _

def isPreProdDeployment =  false
def isTriggeredByIndexing  = currentBuild.getBuildCauses('jenkins.branch.BranchIndexingCause').size() > 0

pipeline {
  agent {
    label 'contenthub-worker-node-t3a.medium-ami-v6'
  }
  options {
    ansiColor("xterm")
    disableConcurrentBuilds()
    timeout(time: pipelineTimeout(), unit: 'HOURS')
  }
  environment {
    DEV_ENVIRONMENT         = "develop"
    STAGING_ENVIRONMENT     = "staging"
    PREPROD_ENVIRONMENT     = "pre-prod"
    PROD_ENVIRONMENT        = "prod"

    DEV_AWS_ACCOUNT_ID      = credentials('ds-contenthub-dev-aws-account-id')
    STAGING_AWS_ACCOUNT_ID  = credentials('ds-contenthub-staging-aws-account-id')
    PREPROD_AWS_ACCOUNT_ID  = credentials('ds-contenthub-pre-prod-aws-account-id')
    PROD_AWS_ACCOUNT_ID     = credentials('ds-contenthub-prod-aws-account-id')

    DEV_ACCOUNT_ROLE        = "arn:aws:iam::${DEV_AWS_ACCOUNT_ID}:role/role-for-jenkins-master"
    STAGING_ACCOUNT_ROLE    = "arn:aws:iam::${STAGING_AWS_ACCOUNT_ID}:role/role-for-jenkins-master"
    PREPROD_ACCOUNT_ROLE    = "arn:aws:iam::${PREPROD_AWS_ACCOUNT_ID}:role/role-for-jenkins-master"
    PROD_ACCOUNT_ROLE       = "arn:aws:iam::${PROD_AWS_ACCOUNT_ID}:role/role-for-jenkins-master"

    SAM_CLI_TELEMETRY       = 0
    FILE_NAME               = './devops/driver.config'
    RELEASE_VERSION         = sh(script: "echo `awk -F 'release:' '{print \$2}' $FILE_NAME`", returnStdout: true).trim()
    GITHUB_TOKEN            = credentials('ds-github-cred')
    GH_TOKEN                = "${GITHUB_TOKEN_PSW}"
    BUILD_TIME              = sh(script: "echo `date +%F_%H-%M-%S`", returnStdout: true).trim()
    SONAR_HOST_URL          = 'https://sonarcloud.io'
    GIT_REPO                = "content-hub"
    PATH                    = "/home/ubuntu/.dotnet/tools:${PATH}"

    CONTENTHUB_APPROVERS    = "/Jenkins/Teams/ContentHub/ApproversList"
  }

  stages {
    stage('PREPROD Approval') {
      when {
        allOf {
          expression { BRANCH_NAME ==~ /(live-release)/ }
          expression { !isTriggeredByIndexing }
        }
      }
      options {
        timeout(time: 2, unit: 'HOURS')   
      }
      steps {
        script {
          def userIdCause = currentBuild.getBuildCauses('hudson.model.Cause$UserIdCause')
          def isTriggeredByUser = currentBuild.getBuildCauses('hudson.model.Cause$UserIdCause').size() > 0
          if (isTriggeredByUser){
            sh "echo Pipeline started by User: ${userIdCause.userId}"
            def userInput = input(
                message: 'Proceed with the PRE-PROD Deployment?',
                parameters: [choice(choices: ['No', 'Yes'], description: 'Select Yes to proceed or No to deploy Staging', name: 'PROCEED')]
            )
            // Check user input
            if (userInput == 'Yes') {
                echo "User confirmed. Continuing with the build."
                isPreProdDeployment = true
            } else {
                isPreProdDeployment = false
            }
          } else {
            error "Neither triggered by user nor by indexing. Failing the pipeline."
          }
        }
      }
    }
    stage("Dotnet Lint") {
      when {
        expression { BRANCH_NAME ==~ /(PR.*)/ }
      }
      steps {
        script {
          println("LINTING")
        }
      }
    }
    stage("Sonar Analysis") {
      when {
        expression { BRANCH_NAME ==~ /(PR.*)/ }
      }
      steps {
        script {
          println("SONAR ANALYSIS")
          samDotnetStage.sonarScanner(
            GIT_REPO: env.GIT_REPO,
            CHANGE_ID: env.CHANGE_ID,
            CHANGE_BRANCH: env.CHANGE_BRANCH,
            CHANGE_TARGET: env.CHANGE_TARGET,
          )
        }
      }
    }

    stage("SAM Build Develop") {
      when {
        expression { BRANCH_NAME ==~ /(main|feat.*)/ }
      }
      steps {
        script {
          samDotnetStage.BuildDebug(
            ACCOUNT_ROLE: DEV_ACCOUNT_ROLE,
            ENVIRONMENT: DEV_ENVIRONMENT
          )
        }
      }
    }
    stage("SAM Deploy Develop") {
      when {
        expression { BRANCH_NAME ==~ /(main)/ }
      }
      steps {
        script {
          samDotnetStage.Deploy(
            ACCOUNT_ROLE: DEV_ACCOUNT_ROLE,
            ENVIRONMENT: DEV_ENVIRONMENT
          )
        }
      }
    }

    stage("SAM Build Staging") {
      when {
        expression { BRANCH_NAME ==~ /(live-release)/ }
        expression { !isPreProdDeployment }
      }
      steps {
        script {
          samDotnetStage.Build(
            ACCOUNT_ROLE: STAGING_ACCOUNT_ROLE,
            ENVIRONMENT: STAGING_ENVIRONMENT
          )
        }
      }
    }
    stage("SAM Deploy Staging") {
      when {
        expression { BRANCH_NAME ==~ /(live-release)/ }
        expression { !isPreProdDeployment }
      }
      steps {
        script {
          samDotnetStage.Deploy(
            ACCOUNT_ROLE: STAGING_ACCOUNT_ROLE,
            ENVIRONMENT: STAGING_ENVIRONMENT
          )
        }
      }
    }

    stage("SAM Build Preprod") {
      when {
        expression { BRANCH_NAME ==~ /(live-release)/ }
        expression { isPreProdDeployment }
      }
      steps {
        script {
          samDotnetStage.Build(
            ACCOUNT_ROLE: PREPROD_ACCOUNT_ROLE,
            ENVIRONMENT: PREPROD_ENVIRONMENT
          )
        }
      }
    }
    stage("SAM Deploy Preprod") {
      when {
        expression { BRANCH_NAME ==~ /(live-release)/ }
        expression { isPreProdDeployment }
      }
      steps {
        script {
          samDotnetStage.Deploy(
            ACCOUNT_ROLE: PREPROD_ACCOUNT_ROLE,
            ENVIRONMENT: PREPROD_ENVIRONMENT
          )
        }
      }
    }

    stage("Release Tag") {
      when {
        expression { BRANCH_NAME ==~ /(live-release)/ }
      }
      steps {
        script {
          samDotnetStage.ReleaseTag(
            RELEASE_TAG: env.RELEASE_VERSION 
          )
        }
      }
    }

    stage("SAM Build Prod") {
      when {
        buildingTag()
      }
      steps {
        script {
          samDotnetStage.Build(
            ACCOUNT_ROLE: PROD_ACCOUNT_ROLE,
            ENVIRONMENT: PROD_ENVIRONMENT
          )
        }
      }
    }

    stage("Approval PROD") {
      when {
        buildingTag()
      }
      steps {
        script {
          samDotnetStage.UserApproval(
            ADDTL_APPROVERS: CONTENTHUB_APPROVERS
          )
        }
      }
    }

    stage("SAM Deploy Prod") {
      when {
        buildingTag()
      }
      steps {
        script {
          samDotnetStage.Deploy(
            ACCOUNT_ROLE: PROD_ACCOUNT_ROLE,
            ENVIRONMENT: PROD_ENVIRONMENT
          )
        }
      }
    }


  }

  post {
    always {
      cleanWs()
    }
  }
}
