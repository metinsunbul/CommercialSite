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
