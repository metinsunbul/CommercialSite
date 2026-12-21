/*
pipeline {
    agent any

    environment {
        COMPOSE_PROJECT_NAME = 'commercial-site'
        DOCKER_REGISTRY = 'kbugra2014/commercialsite-'
    }

    stages {
        stage('Checkout') {
            steps {
                checkout scm
            }
        }

        stage('Build') {
            steps {
                dir('src') {
                    sh 'docker compose -f docker-compose.yml -f docker-compose.override.yml build'
                }
            }
        }

        stage('Test') {
            steps {
                dir('src') {
                    sh '''
                        docker rm -f dotnet-test || true
                        docker create --name dotnet-test -w /src mcr.microsoft.com/dotnet/sdk:7.0 dotnet test commercial-site.sln
                        docker cp . dotnet-test:/src
                        docker start -a dotnet-test
                        docker rm -f dotnet-test
                    '''
                }
            }
        }

        stage('Push to Docker Hub') {
            steps {
                withCredentials([usernamePassword(credentialsId: 'dockerhub-creds', usernameVariable: 'DOCKER_USER', passwordVariable: 'DOCKER_PASS')]) {
                    sh '''
                        echo "$DOCKER_PASS" | docker login -u "$DOCKER_USER" --password-stdin

                        for service in catalogapi basketapi discountapi discountgrpc orderapi; do
                            docker tag ${DOCKER_REGISTRY}${service}:latest ${DOCKER_REGISTRY}${service}:v${BUILD_NUMBER}
                            docker push ${DOCKER_REGISTRY}${service}:v${BUILD_NUMBER}
                            docker push ${DOCKER_REGISTRY}${service}:latest
                        done
                    '''
                }
            }
        }

        stage('Deploy') {
            steps {
                dir('src') {
                    withCredentials([file(credentialsId: 'commercial-site-env', variable: 'ENV_FILE')]) {
                        sh '''
                            cp "$ENV_FILE" .env
                            docker compose -f docker-compose.yml -f docker-compose.override.yml up -d --remove-orphans
                        '''
                    }
                }
            }
        }
    }

    post {
        always {
            dir('src') {
                sh 'rm -f .env'
            }
            sh 'docker rm -f dotnet-test || true'
            sh 'docker logout || true'
            sh 'docker image prune -f'
        }
    }
}

*/


/*

pipeline {
    agent any

    options {
        // Prevents simultaneous execution/collisions on the host
        lock('commercial-site-pipeline-lock')
    }

    environment {
        COMPOSE_PROJECT_NAME = 'commercial-site'
        DOCKER_REGISTRY = 'kbugra2014/commercialsite-'
    }

    stages {
        stage('Check Active Environment') {
            steps {
                script {
                    // Checks if any running container has the commercial-site compose label
                    def isComposeUp = sh(
                        script: "docker ps --filter 'label=com.docker.compose.project=${COMPOSE_PROJECT_NAME}' -q | grep -q .",
                        returnStatus: true
                    ) == 0

                    env.RUN_COMPOSE = isComposeUp.toString()
                    if (!isComposeUp) {
                        echo "Docker Compose (${COMPOSE_PROJECT_NAME}) is not running. Skipping pipeline."
                    }
                }
            }
        }

        stage('Checkout') {
            when { expression { env.RUN_COMPOSE == 'true' } }
            steps {
                checkout scm
            }
        }

        stage('Build') {
            when { expression { env.RUN_COMPOSE == 'true' } }
            steps {
                dir('src') {
                    sh 'docker compose -f docker-compose.yml -f docker-compose.override.yml build'
                }
            }
        }

        stage('Test') {
            when { expression { env.RUN_COMPOSE == 'true' } }
            steps {
                dir('src') {
                    sh '''
                        docker rm -f dotnet-test-compose || true
                        docker create --name dotnet-test-compose -w /src mcr.microsoft.com/dotnet/sdk:7.0 dotnet test commercial-site.sln
                        docker cp . dotnet-test-compose:/src
                        docker start -a dotnet-test-compose
                        docker rm -f dotnet-test-compose
                    '''
                }
            }
        }

        stage('Push to Docker Hub') {
            when { expression { env.RUN_COMPOSE == 'true' } }
            steps {
                withCredentials([usernamePassword(credentialsId: 'dockerhub-creds', usernameVariable: 'DOCKER_USER', passwordVariable: 'DOCKER_PASS')]) {
                    sh '''
                        echo "$DOCKER_PASS" | docker login -u "$DOCKER_USER" --password-stdin

                        for service in catalogapi basketapi discountapi discountgrpc orderapi; do
                            docker tag ${DOCKER_REGISTRY}${service}:latest ${DOCKER_REGISTRY}${service}:v${BUILD_NUMBER}
                            docker push ${DOCKER_REGISTRY}${service}:v${BUILD_NUMBER}
                            docker push ${DOCKER_REGISTRY}${service}:latest
                        done
                    '''
                }
            }
        }

        stage('Deploy') {
            when { expression { env.RUN_COMPOSE == 'true' } }
            steps {
                dir('src') {
                    withCredentials([file(credentialsId: 'commercial-site-env', variable: 'ENV_FILE')]) {
                        sh '''
                            cp "$ENV_FILE" .env
                            docker compose -f docker-compose.yml -f docker-compose.override.yml up -d --remove-orphans
                        '''
                    }
                }
            }
        }
    }

    post {
        always {
            script {
                if (env.RUN_COMPOSE == 'true') {
                    dir('src') {
                        sh 'rm -f .env'
                    }
                    sh 'docker rm -f dotnet-test-compose || true'
                    sh 'docker logout || true'
                    sh 'docker image prune -f'
                }
            }
        }
    }
}

*/

/*


How It Works on a Single Branch (main)

• When you push with [compose] in your commit message (e.g., git commit -m "update catalog [compose]"):
	• commercial-site-cicd automatically shuts down Kubernetes (kubectl delete -f k8s/ --ignore-not-found) and deploys Docker Compose.
	• CommercialSite-K8s sees [compose] and skips immediately.
• When you push with [k8s] in your commit message (e.g., git commit -m "update order api [k8s]"):
	• CommercialSite-K8s automatically shuts down Docker Compose (docker compose down) and deploys Kubernetes.
	• commercial-site-cicd sees [k8s] and skips immediately.
• If you push without any tag, it checks which environment is currently running (just like your current setup) and runs that one!


*/

pipeline {
    agent any

    options {
        lock('commercial-site-pipeline-lock')
    }

    environment {
        COMPOSE_PROJECT_NAME = 'commercial-site'
        DOCKER_REGISTRY = 'kbugra2014/commercialsite-'
    }

    stages {
        stage('Checkout') {
            steps {
                checkout scm
            }
        }

        stage('Check Target Environment') {
            steps {
                script {
                    def commitMsg = sh(script: 'git log -1 --pretty=%B', returnStdout: true).trim()
                    def isComposeCurrentlyUp = sh(
                        script: "docker ps --filter 'label=com.docker.compose.project=${COMPOSE_PROJECT_NAME}' -q | grep -q .",
                        returnStatus: true
                    ) == 0

                    // Run if commit message has [compose], OR if no tag is given and compose is already active
                    def shouldRun = commitMsg.contains('[compose]') || (!commitMsg.contains('[k8s]') && isComposeCurrentlyUp)
                    env.RUN_COMPOSE = shouldRun.toString()

                    if (!shouldRun) {
                        echo "Skipping Docker Compose pipeline (Target is Kubernetes)."
                    }
                }
            }
        }

        stage('Build') {
            when { expression { env.RUN_COMPOSE == 'true' } }
            steps {
                dir('src') {
                    sh 'docker compose -f docker-compose.yml -f docker-compose.override.yml build'
                }
            }
        }

        stage('Test') {
            when { expression { env.RUN_COMPOSE == 'true' } }
            steps {
                dir('src') {
                    sh '''
                        docker rm -f dotnet-test-compose || true
                        docker create --name dotnet-test-compose -w /src mcr.microsoft.com/dotnet/sdk:7.0 dotnet test commercial-site.sln
                        docker cp . dotnet-test-compose:/src
                        docker start -a dotnet-test-compose
                        docker rm -f dotnet-test-compose
                    '''
                }
            }
        }

        stage('Push to Docker Hub') {
            when { expression { env.RUN_COMPOSE == 'true' } }
            steps {
                withCredentials([usernamePassword(credentialsId: 'dockerhub-creds', usernameVariable: 'DOCKER_USER', passwordVariable: 'DOCKER_PASS')]) {
                    sh '''
                        echo "$DOCKER_PASS" | docker login -u "$DOCKER_USER" --password-stdin

                        for service in catalogapi basketapi discountapi discountgrpc orderapi; do
                            docker tag ${DOCKER_REGISTRY}${service}:latest ${DOCKER_REGISTRY}${service}:v${BUILD_NUMBER}
                            docker push ${DOCKER_REGISTRY}${service}:v${BUILD_NUMBER}
                            docker push ${DOCKER_REGISTRY}${service}:latest
                        done
                    '''
                }
            }
        }

        stage('Deploy') {
            when { expression { env.RUN_COMPOSE == 'true' } }
            steps {
                // Automatically tear down Kubernetes first so both never run at once
                withCredentials([file(credentialsId: 'kubeconfig-creds', variable: 'KUBECONFIG_FILE')]) {
                    sh 'KUBECONFIG="$KUBECONFIG_FILE" kubectl delete -f k8s/ --ignore-not-found || true'
                }
                dir('src') {
                    withCredentials([file(credentialsId: 'commercial-site-env', variable: 'ENV_FILE')]) {
                        sh '''
                            cp "$ENV_FILE" .env
                            docker compose -f docker-compose.yml -f docker-compose.override.yml up -d --remove-orphans
                        '''
                    }
                }
            }
        }
    }

    post {
        always {
            script {
                if (env.RUN_COMPOSE == 'true') {
                    dir('src') {
                        sh 'rm -f .env'
                    }
                    sh 'docker rm -f dotnet-test-compose || true'
                    sh 'docker logout || true'
                    sh 'docker image prune -f'
                }
            }
        }
    }
}
